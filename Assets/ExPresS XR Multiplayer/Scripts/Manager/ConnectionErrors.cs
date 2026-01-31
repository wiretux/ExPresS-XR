namespace ExPresSXR.Multiplayer.Manager
{
    public class ConnectionErrors
    {
        public const string CLIENT_STARTING_ERROR = "Error while starting the client";
        public const string DISCOVERY_WRONG_DATA = "Discovery error! Unexpected answer";
        public const string DISCOVERY_TIMEOUT = "Discovery Timeout! Server not found";
        public const string CONNECTION_INVALID_SECRET = "The secret of the server and client do not match";
        public const string CONNECTION_TIMEOUT = "Connection timeout! Server not found";
        public const string CONNECTION_LOST = "Lost connection to the server";
        public const string NO_GAME_SCENE = "The game scene index does not exist";
    }
}