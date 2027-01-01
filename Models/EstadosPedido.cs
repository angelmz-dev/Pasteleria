namespace Pasteleria.Models
{
    public static class EstadosPedido
    {
        public const string Pendiente = "Pendiente";
        public const string Confirmado = "Confirmado";
        public const string EnProduccion = "EnProduccion";
        public const string Listo = "Listo";
        public const string Entregado = "Entregado";
        public const string Cancelado = "Cancelado";

        public static readonly IReadOnlyList<string> Todos = new[]
        {
            Pendiente,
            Confirmado,
            EnProduccion,
            Listo,
            Entregado,
            Cancelado
        };

        private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> Transiciones =
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
            {
                [Pendiente] = new[] { Confirmado, Cancelado },
                [Confirmado] = new[] { EnProduccion, Cancelado },
                [EnProduccion] = new[] { Listo, Cancelado },
                [Listo] = new[] { Entregado, Cancelado },
                [Entregado] = Array.Empty<string>(),
                [Cancelado] = Array.Empty<string>()
            };

        public static string? Normalizar(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return null;
            }

            var limpio = estado.Trim();
            foreach (var valido in Todos)
            {
                if (valido.Equals(limpio, StringComparison.OrdinalIgnoreCase))
                {
                    return valido;
                }
            }

            return null;
        }

        public static IReadOnlyList<string> ObtenerTransicionesPermitidas(string estadoActual)
        {
            if (string.IsNullOrWhiteSpace(estadoActual))
            {
                return Array.Empty<string>();
            }

            return Transiciones.TryGetValue(estadoActual.Trim(), out var permitidas)
                ? permitidas
                : Array.Empty<string>();
        }

        public static bool EsTransicionValida(string estadoActual, string nuevoEstado)
        {
            var actualNormalizado = Normalizar(estadoActual);
            var nuevoNormalizado = Normalizar(nuevoEstado);

            if (actualNormalizado == null || nuevoNormalizado == null)
            {
                return false;
            }

            var permitidas = ObtenerTransicionesPermitidas(actualNormalizado);
            return permitidas.Contains(nuevoNormalizado, StringComparer.OrdinalIgnoreCase);
        }
    }
}

