#include "ws_server.hpp"

#include <winsock2.h>
#include <ws2tcpip.h>

#include <algorithm>
#include <array>
#include <cctype>
#include <cstring>
#include <sstream>

namespace helios {
namespace {

constexpr const char* kWsMagicGuid = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

uint32_t RotL(uint32_t v, unsigned int bits) {
    return (v << bits) | (v >> (32 - bits));
}

// Compact FIPS 180-4 SHA-1 solely for RFC 6455 Sec-WebSocket-Accept handshake.
std::array<uint8_t, 20> Sha1(const std::string& input) {
    std::vector<uint8_t> data(input.begin(), input.end());
    const uint64_t bit_len = static_cast<uint64_t>(data.size()) * 8;
    data.push_back(0x80);
    while ((data.size() % 64) != 56) {
        data.push_back(0x00);
    }
    for (int i = 7; i >= 0; --i) {
        data.push_back(static_cast<uint8_t>((bit_len >> (i * 8)) & 0xFF));
    }

    uint32_t h0 = 0x67452301;
    uint32_t h1 = 0xEFCDAB89;
    uint32_t h2 = 0x98BADCFE;
    uint32_t h3 = 0x10325476;
    uint32_t h4 = 0xC3D2E1F0;

    for (std::size_t chunk = 0; chunk < data.size(); chunk += 64) {
        uint32_t w[80]{};
        for (int i = 0; i < 16; ++i) {
            const std::size_t o = chunk + static_cast<std::size_t>(i * 4);
            w[i] = (static_cast<uint32_t>(data[o]) << 24) |
                   (static_cast<uint32_t>(data[o + 1]) << 16) |
                   (static_cast<uint32_t>(data[o + 2]) << 8) |
                   static_cast<uint32_t>(data[o + 3]);
        }
        for (int i = 16; i < 80; ++i) {
            w[i] = RotL(w[i - 3] ^ w[i - 8] ^ w[i - 14] ^ w[i - 16], 1);
        }

        uint32_t a = h0, b = h1, c = h2, d = h3, e = h4;
        for (int i = 0; i < 80; ++i) {
            uint32_t f = 0, k = 0;
            if (i < 20) {
                f = (b & c) | ((~b) & d);
                k = 0x5A827999;
            } else if (i < 40) {
                f = b ^ c ^ d;
                k = 0x6ED9EBA1;
            } else if (i < 60) {
                f = (b & c) | (b & d) | (c & d);
                k = 0x8F1BBCDC;
            } else {
                f = b ^ c ^ d;
                k = 0xCA62C1D6;
            }
            const uint32_t temp = RotL(a, 5) + f + e + k + w[i];
            e = d;
            d = c;
            c = RotL(b, 30);
            b = a;
            a = temp;
        }

        h0 += a;
        h1 += b;
        h2 += c;
        h3 += d;
        h4 += e;
    }

    std::array<uint8_t, 20> out{};
    const uint32_t hs[5] = {h0, h1, h2, h3, h4};
    for (int i = 0; i < 5; ++i) {
        out[i * 4 + 0] = static_cast<uint8_t>((hs[i] >> 24) & 0xFF);
        out[i * 4 + 1] = static_cast<uint8_t>((hs[i] >> 16) & 0xFF);
        out[i * 4 + 2] = static_cast<uint8_t>((hs[i] >> 8) & 0xFF);
        out[i * 4 + 3] = static_cast<uint8_t>(hs[i] & 0xFF);
    }
    return out;
}

std::string Base64Encode(const uint8_t* data, std::size_t len) {
    static constexpr char kTable[] = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
    std::string out;
    out.reserve(((len + 2) / 3) * 4);
    for (std::size_t i = 0; i < len; i += 3) {
        const uint32_t a = data[i];
        const uint32_t b = (i + 1 < len) ? data[i + 1] : 0;
        const uint32_t c = (i + 2 < len) ? data[i + 2] : 0;
        const uint32_t triple = (a << 16) | (b << 8) | c;
        out.push_back(kTable[(triple >> 18) & 0x3F]);
        out.push_back(kTable[(triple >> 12) & 0x3F]);
        out.push_back((i + 1 < len) ? kTable[(triple >> 6) & 0x3F] : '=');
        out.push_back((i + 2 < len) ? kTable[triple & 0x3F] : '=');
    }
    return out;
}

std::string Trim(const std::string& s) {
    std::size_t a = 0;
    while (a < s.size() && std::isspace(static_cast<unsigned char>(s[a]))) ++a;
    std::size_t b = s.size();
    while (b > a && std::isspace(static_cast<unsigned char>(s[b - 1]))) --b;
    return s.substr(a, b - a);
}

std::string ToLower(std::string s) {
    std::transform(s.begin(), s.end(), s.begin(), [](unsigned char c) {
        return static_cast<char>(std::tolower(c));
    });
    return s;
}

bool ConstantTimeEquals(const std::string& a, const std::string& b) {
    if (a.size() != b.size()) {
        return false;
    }
    unsigned char diff = 0;
    for (std::size_t i = 0; i < a.size(); ++i) {
        diff |= static_cast<unsigned char>(a[i] ^ b[i]);
    }
    return diff == 0;
}

bool RecvExact(SOCKET s, uint8_t* buf, std::size_t len) {
    std::size_t got = 0;
    while (got < len) {
        const int n = recv(s, reinterpret_cast<char*>(buf + got), static_cast<int>(len - got), 0);
        if (n <= 0) return false;
        got += static_cast<std::size_t>(n);
    }
    return true;
}

bool SendAll(SOCKET s, const uint8_t* buf, std::size_t len) {
    std::size_t sent = 0;
    while (sent < len) {
        const int n = send(s, reinterpret_cast<const char*>(buf + sent), static_cast<int>(len - sent), 0);
        if (n <= 0) return false;
        sent += static_cast<std::size_t>(n);
    }
    return true;
}

}  // namespace

WsServer::~WsServer() {
    Stop();
}

bool WsServer::Start(const std::string& bind_address,
                     uint16_t port,
                     const std::string& path,
                     const std::string& auth_token,
                     MessageHandler on_message,
                     ConnectHandler on_connect,
                     bool allow_ephemeral_fallback) {
    if (running_.load()) return true;

    WSADATA wsa{};
    if (WSAStartup(MAKEWORD(2, 2), &wsa) != 0) {
        return false;
    }

    bind_address_ = bind_address.empty() ? "127.0.0.1" : bind_address;
    port_ = port;
    path_ = path.empty() ? "/bridge" : path;
    auth_token_ = auth_token;
    on_message_ = std::move(on_message);
    on_connect_ = std::move(on_connect);

    SOCKET ls = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (ls == INVALID_SOCKET) {
        WSACleanup();
        return false;
    }

    BOOL reuse = TRUE;
    setsockopt(ls, SOL_SOCKET, SO_REUSEADDR, reinterpret_cast<const char*>(&reuse), sizeof(reuse));

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(port_);
    if (inet_pton(AF_INET, bind_address_.c_str(), &addr.sin_addr) != 1) {
        inet_pton(AF_INET, "127.0.0.1", &addr.sin_addr);
    }

    if (bind(ls, reinterpret_cast<const sockaddr*>(&addr), sizeof(addr)) == SOCKET_ERROR) {
        const int err = WSAGetLastError();
        if (allow_ephemeral_fallback && port_ != 0 && err == WSAEADDRINUSE) {
            addr.sin_port = 0;
            if (bind(ls, reinterpret_cast<const sockaddr*>(&addr), sizeof(addr)) == SOCKET_ERROR) {
                closesocket(ls);
                WSACleanup();
                return false;
            }
        } else {
            closesocket(ls);
            WSACleanup();
            return false;
        }
    }

    sockaddr_in bound{};
    int bound_len = sizeof(bound);
    if (getsockname(ls, reinterpret_cast<sockaddr*>(&bound), &bound_len) == 0) {
        bound_port_.store(ntohs(bound.sin_port));
    } else {
        bound_port_.store(port_);
    }

    if (listen(ls, 4) == SOCKET_ERROR) {
        closesocket(ls);
        WSACleanup();
        return false;
    }

    listen_socket_.store(static_cast<std::uintptr_t>(ls));
    running_.store(true);
    accept_thread_ = std::thread([this]() { AcceptLoop(); });
    return true;
}

void WsServer::CloseClientSocket(std::uintptr_t sock_raw) {
    std::lock_guard<std::mutex> lock(send_mutex_);
    std::uintptr_t expected = sock_raw;
    client_socket_.compare_exchange_strong(expected, static_cast<std::uintptr_t>(INVALID_SOCKET));
    auto sock = static_cast<SOCKET>(sock_raw);
    if (sock != INVALID_SOCKET) {
        shutdown(sock, SD_BOTH);
        closesocket(sock);
    }
}

void WsServer::Stop() {
    if (!running_.exchange(false)) {
        return;
    }

    {
        std::lock_guard<std::mutex> lock(send_mutex_);
        const auto cs = static_cast<SOCKET>(client_socket_.exchange(static_cast<std::uintptr_t>(INVALID_SOCKET)));
        if (cs != INVALID_SOCKET) {
            shutdown(cs, SD_BOTH);
            closesocket(cs);
        }
    }

    const auto ls = static_cast<SOCKET>(listen_socket_.exchange(static_cast<std::uintptr_t>(INVALID_SOCKET)));
    if (ls != INVALID_SOCKET) {
        closesocket(ls);
    }

    if (accept_thread_.joinable()) {
        accept_thread_.join();
    }

    WSACleanup();
}

void WsServer::AcceptLoop() {
    while (running_.load()) {
        const auto ls = static_cast<SOCKET>(listen_socket_.load());
        if (ls == INVALID_SOCKET) break;

        SOCKET client = accept(ls, nullptr, nullptr);
        if (client == INVALID_SOCKET) {
            if (!running_.load()) break;
            continue;
        }

        HandleClient(static_cast<std::uintptr_t>(client));
    }
}

bool WsServer::PerformHandshake(std::uintptr_t sock_raw) {
    auto sock = static_cast<SOCKET>(sock_raw);
    std::string req;
    req.reserve(1024);
    char chunk[4096];
    std::size_t header_end = std::string::npos;

    while (req.size() < 8192) {
        const std::size_t room = 8192 - req.size();
        const int to_read = static_cast<int>(std::min<std::size_t>(sizeof(chunk), room));
        const int n = recv(sock, chunk, to_read, 0);
        if (n <= 0) return false;
        req.append(chunk, static_cast<std::size_t>(n));
        header_end = req.find("\r\n\r\n");
        if (header_end != std::string::npos) {
            break;
        }
    }
    if (header_end == std::string::npos) {
        return false;
    }

    std::istringstream iss(req.substr(0, header_end + 2));
    std::string request_line;
    if (!std::getline(iss, request_line)) return false;
    if (!request_line.empty() && request_line.back() == '\r') request_line.pop_back();

    // Parse "GET <target> HTTP/1.1" and validate path.
    std::istringstream rl(request_line);
    std::string method, target;
    rl >> method >> target;
    if (method != "GET" || target.empty()) {
        const std::string resp =
            "HTTP/1.1 400 Bad Request\r\n"
            "Content-Length: 0\r\n"
            "Connection: close\r\n\r\n";
        SendAll(sock, reinterpret_cast<const uint8_t*>(resp.data()), resp.size());
        return false;
    }
    const auto qpos = target.find('?');
    if (qpos != std::string::npos) {
        target.resize(qpos);
    }
    if (target.size() > 1 && target.back() == '/') {
        target.pop_back();
    }
    std::string expected_path = path_;
    if (expected_path.size() > 1 && expected_path.back() == '/') {
        expected_path.pop_back();
    }
    if (target != expected_path) {
        const std::string resp =
            "HTTP/1.1 404 Not Found\r\n"
            "Content-Length: 0\r\n"
            "Connection: close\r\n\r\n";
        SendAll(sock, reinterpret_cast<const uint8_t*>(resp.data()), resp.size());
        return false;
    }

    std::string line;
    std::string ws_key;
    std::string auth_header;
    while (std::getline(iss, line)) {
        if (!line.empty() && line.back() == '\r') line.pop_back();
        const auto colon = line.find(':');
        if (colon == std::string::npos) continue;
        const std::string name = ToLower(Trim(line.substr(0, colon)));
        const std::string value = Trim(line.substr(colon + 1));
        if (name == "sec-websocket-key") {
            ws_key = value;
        } else if (name == "authorization") {
            auth_header = value;
        }
    }

    if (!auth_token_.empty()) {
        const std::string expected = "Bearer " + auth_token_;
        if (!ConstantTimeEquals(auth_header, expected)) {
            const std::string resp =
                "HTTP/1.1 401 Unauthorized\r\n"
                "Content-Length: 0\r\n"
                "Connection: close\r\n\r\n";
            SendAll(sock, reinterpret_cast<const uint8_t*>(resp.data()), resp.size());
            return false;
        }
    }

    if (ws_key.empty()) {
        const std::string resp =
            "HTTP/1.1 400 Bad Request\r\n"
            "Content-Length: 0\r\n"
            "Connection: close\r\n\r\n";
        SendAll(sock, reinterpret_cast<const uint8_t*>(resp.data()), resp.size());
        return false;
    }

    const auto digest = Sha1(ws_key + kWsMagicGuid);
    const std::string accept_val = Base64Encode(digest.data(), digest.size());
    const std::string resp =
        "HTTP/1.1 101 Switching Protocols\r\n"
        "Upgrade: websocket\r\n"
        "Connection: Upgrade\r\n"
        "Sec-WebSocket-Accept: " + accept_val + "\r\n\r\n";
    return SendAll(sock, reinterpret_cast<const uint8_t*>(resp.data()), resp.size());
}

void WsServer::HandleClient(std::uintptr_t sock_raw) {
    auto sock = static_cast<SOCKET>(sock_raw);

    // Disable Nagle's algorithm to avoid 40-200ms delayed-ACK stalls on loopback JSON-RPC.
    BOOL nodelay = TRUE;
    setsockopt(sock, IPPROTO_TCP, TCP_NODELAY, reinterpret_cast<const char*>(&nodelay), sizeof(nodelay));

    // Bound handshake wait so half-open probes cannot block AcceptLoop indefinitely.
    DWORD hs_timeout_ms = 3000;
    setsockopt(sock, SOL_SOCKET, SO_RCVTIMEO, reinterpret_cast<const char*>(&hs_timeout_ms), sizeof(hs_timeout_ms));

    if (!PerformHandshake(sock_raw)) {
        closesocket(sock);
        return;
    }

    DWORD no_timeout = 0;
    setsockopt(sock, SOL_SOCKET, SO_RCVTIMEO, reinterpret_cast<const char*>(&no_timeout), sizeof(no_timeout));

    client_socket_.store(sock_raw);
    if (on_connect_) {
        on_connect_();
    }

    std::string fragmented;
    while (running_.load()) {
        uint8_t header[2]{};
        if (!RecvExact(sock, header, 2)) break;

        const bool fin = (header[0] & 0x80) != 0;
        const uint8_t opcode = header[0] & 0x0F;
        const bool masked = (header[1] & 0x80) != 0;
        uint64_t payload_len = header[1] & 0x7F;

        if (payload_len == 126) {
            uint8_t ext[2]{};
            if (!RecvExact(sock, ext, 2)) break;
            payload_len = (static_cast<uint64_t>(ext[0]) << 8) | ext[1];
        } else if (payload_len == 127) {
            uint8_t ext[8]{};
            if (!RecvExact(sock, ext, 8)) break;
            payload_len = 0;
            for (int i = 0; i < 8; ++i) {
                payload_len = (payload_len << 8) | ext[i];
            }
        }

        // Guard against oversized frames on loopback.
        if (payload_len > 16ULL * 1024ULL * 1024ULL) break;

        uint8_t mask[4]{};
        if (masked && !RecvExact(sock, mask, 4)) break;

        std::string payload(static_cast<std::size_t>(payload_len), '\0');
        if (payload_len > 0 && !RecvExact(sock, reinterpret_cast<uint8_t*>(payload.data()), static_cast<std::size_t>(payload_len))) {
            break;
        }

        if (masked) {
            for (std::size_t i = 0; i < payload.size(); ++i) {
                payload[i] = static_cast<char>(static_cast<uint8_t>(payload[i]) ^ mask[i & 3]);
            }
        }

        if (opcode == 0x8) {
            SendFrame(sock_raw, 0x8, {});
            break;
        }
        if (opcode == 0x9) {
            SendFrame(sock_raw, 0xA, payload);
            continue;
        }
        if (opcode == 0xA) {
            continue;
        }

        if (opcode == 0x1) {
            fragmented = std::move(payload);
        } else if (opcode == 0x0) {
            fragmented.append(payload);
        }

        if (fin && !fragmented.empty()) {
            if (on_message_) {
                on_message_(fragmented);
            }
            fragmented.clear();
        }
    }

    CloseClientSocket(sock_raw);
}

bool WsServer::SendFrame(std::uintptr_t sock_raw, uint8_t opcode, const std::string& payload) {
    if (sock_raw == static_cast<std::uintptr_t>(INVALID_SOCKET)) return false;

    std::lock_guard<std::mutex> lock(send_mutex_);
    if (client_socket_.load() != sock_raw) return false;
    auto sock = static_cast<SOCKET>(sock_raw);
    if (sock == INVALID_SOCKET) return false;

    std::vector<uint8_t> frame;
    frame.reserve(payload.size() + 10);
    frame.push_back(static_cast<uint8_t>(0x80 | (opcode & 0x0F)));

    const uint64_t len = payload.size();
    if (len < 126) {
        frame.push_back(static_cast<uint8_t>(len));
    } else if (len <= 0xFFFF) {
        frame.push_back(126);
        frame.push_back(static_cast<uint8_t>((len >> 8) & 0xFF));
        frame.push_back(static_cast<uint8_t>(len & 0xFF));
    } else {
        frame.push_back(127);
        for (int i = 7; i >= 0; --i) {
            frame.push_back(static_cast<uint8_t>((len >> (i * 8)) & 0xFF));
        }
    }

    frame.insert(frame.end(), payload.begin(), payload.end());
    return SendAll(sock, frame.data(), frame.size());
}

bool WsServer::SendText(const std::string& json) {
    const auto cs = client_socket_.load();
    if (cs == static_cast<std::uintptr_t>(INVALID_SOCKET)) {
        return false;
    }
    return SendFrame(cs, 0x1, json);
}

}  // namespace helios
