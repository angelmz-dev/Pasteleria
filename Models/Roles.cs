namespace Pasteleria.Models
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Cliente = "Cliente";

        public static string Normalizar(string? rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
            {
                return Cliente;
            }

            if (rol.Equals(Admin, StringComparison.OrdinalIgnoreCase))
            {
                return Admin;
            }

            return Cliente;
        }
    }
}

