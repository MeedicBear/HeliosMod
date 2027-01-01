namespace HeliosMod.Protocol;

public static class ProtocolConstants
{
    public const string ProtocolVersion = "1.0";

    public static class Events
    {
        public const string BridgeHello = "bridge.hello";
        public const string PlayerJoined = "player.joined";
        public const string PlayerLeft = "player.left";
        public const string PlayerChat = "player.chat";
        public const string PlayerCommand = "player.command";
        public const string ConsoleCommand = "console.command";
        public const string PlayerDied = "player.died";
        public const string ProspectStateChanged = "prospect.stateChanged";
        public const string ServerHeartbeat = "server.heartbeat";
        public const string CreatureKilled = "creature.killed";
        public const string ItemCrafted = "item.crafted";
        public const string StructurePlaced = "structure.placed";
        public const string StructureRemoved = "structure.removed";
        public const string WeatherChanged = "weather.changed";
    }

    public static class Methods
    {
        public const string ServerGetState = "server.getState";
        public const string ServerBroadcast = "server.broadcast";
        public const string ServerLog = "server.log";
        public const string PlayersList = "players.list";
        public const string PlayerSendMessage = "player.sendMessage";
        public const string PlayerTeleport = "player.teleport";
        public const string PlayerKick = "player.kick";
        public const string PlayerGiveItem = "player.giveItem";
        public const string PlayerSetAdminFlag = "player.setAdminFlag";
        public const string PlayerJump = "player.jump";
        public const string PlayerSetHealth = "player.setHealth";
        public const string PlayerSetSpeed = "player.setSpeed";
        public const string PlayerGetInventory = "player.getInventory";
        public const string PlayerClearInventory = "player.clearInventory";
        public const string PlayerBan = "player.ban";
        public const string PlayerUnban = "player.unban";
        public const string ServerSetTime = "server.setTime";
        public const string ServerSetWeather = "server.setWeather";
        public const string ServerButcher = "server.butcher";
        public const string ServerSpawnCreature = "server.spawnCreature";
        public const string ServerSaveProspect = "server.saveProspect";
        public const string ServerShutdown = "server.shutdown";
        public const string PlayerRevive = "player.revive";
        public const string PlayerRepair = "player.repair";
        public const string PlayerRefill = "player.refill";
        public const string PlayerSpectate = "player.spectate";
        public const string PlayerAddXp = "player.addXp";
        public const string PlayerGetDetails = "player.getDetails";
        public const string BridgeSetInterceptRules = "bridge.setInterceptRules";
        public const string UeCallUFunction = "ue.callUFunction";
    }

    public static class ErrorCodes
    {
        public const int ParseError = -32700;
        public const int InvalidRequest = -32600;
        public const int MethodNotFound = -32601;
        public const int InvalidParams = -32602;
        public const int InternalError = -32603;

        public const int SymbolNotResolved = -32001;
        public const int PlayerNotFound = -32002;
        public const int GameThreadTimeout = -32003;
        public const int Unauthorized = -32004;
    }
}
