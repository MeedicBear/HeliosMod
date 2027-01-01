#pragma once

#include <atomic>
#include <cstdint>
#include <functional>
#include <mutex>
#include <string>
#include <thread>
#include <vector>

namespace helios {

// Minimal self-contained RFC 6455 loopback WebSocket server over WinSock2.
// Binds strictly to loopback (default 127.0.0.1) and requires Authorization: Bearer <token>.
class WsServer {
public:
    using MessageHandler = std::function<void(const std::string& message)>;
    using ConnectHandler = std::function<void()>;

    WsServer() = default;
    ~WsServer();

    WsServer(const WsServer&) = delete;
    WsServer& operator=(const WsServer&) = delete;

    bool Start(const std::string& bind_address,
               uint16_t port,
               const std::string& path,
               const std::string& auth_token,
               MessageHandler on_message,
               ConnectHandler on_connect,
               bool allow_ephemeral_fallback = false);

    void Stop();
    bool SendText(const std::string& json);
    bool HasClient() const { return client_socket_.load() != ~static_cast<std::uintptr_t>(0); }
    uint16_t BoundPort() const { return bound_port_.load(); }

private:
    void AcceptLoop();
    void HandleClient(std::uintptr_t sock);
    bool PerformHandshake(std::uintptr_t sock);
    bool SendFrame(std::uintptr_t sock, uint8_t opcode, const std::string& payload);
    void CloseClientSocket(std::uintptr_t sock_raw);

    std::string bind_address_{"127.0.0.1"};
    uint16_t port_{27845};
    std::string path_{"/bridge"};
    std::string auth_token_;
    MessageHandler on_message_;
    ConnectHandler on_connect_;

    std::atomic<bool> running_{false};
    std::atomic<uint16_t> bound_port_{0};
    std::atomic<std::uintptr_t> listen_socket_{~static_cast<std::uintptr_t>(0)};
    std::atomic<std::uintptr_t> client_socket_{~static_cast<std::uintptr_t>(0)};
    std::mutex send_mutex_;
    std::thread accept_thread_;
};

}  // namespace helios
