namespace Pasteleria.Models
{
    public static class CanalesOrigen
    {
        public const string Web = "Web";
        public const string WhatsApp = "WhatsApp";
        public const string Instagram = "Instagram";
        public const string Local = "Local";

        public static readonly IReadOnlyList<string> Todos = new[]
        {
            Web,
            WhatsApp,
            Instagram,
            Local
        };

        public static string? Normalizar(string? canal)
        {
            if (string.IsNullOrWhiteSpace(canal))
            {
                return null;
            }

            var limpio = canal.Trim();
            foreach (var valido in Todos)
            {
                if (valido.Equals(limpio, StringComparison.OrdinalIgnoreCase))
                {
                    return valido;
                }
            }

            return null;
        }

        public static bool EsValido(string? canal) => Normalizar(canal) != null;
    }
}

