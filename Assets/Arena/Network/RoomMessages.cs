using Fusion;

namespace Arena.Network
{
    /// <summary>Traduz os motivos do Fusion para mensagens que o jogador entende.</summary>
    public static class RoomMessages
    {
        public const string InvalidCode = "Código inválido. Confira e tente de novo.";
        public const string Connecting = "Conectando...";
        public const string GameNotFound = "Sala não encontrada";
        public const string GameFull = "Sala cheia";
        public const string DisconnectedByPluginLogic = "O Host encerrou a sessão";
        public const string ConnectionLost = "A conexão caiu. Entre de novo para continuar com os seus pontos.";
        public const string Unknown = "Não foi possível iniciar a partida. Motivo: ";

        public static string For(ShutdownReason reason)
        {
            switch (reason)
            {
                case ShutdownReason.Ok:
                    return "";
                case ShutdownReason.GameNotFound:
                    return GameNotFound;
                case ShutdownReason.GameIsFull:
                    return GameFull;
                case ShutdownReason.DisconnectedByPluginLogic:
                    return DisconnectedByPluginLogic;
                case ShutdownReason.ConnectionTimeout:
                case ShutdownReason.PhotonCloudTimeout:
                    return ConnectionLost;

            }


            return Unknown + reason;
        }
    }
}
