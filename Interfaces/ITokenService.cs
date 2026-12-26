using Pasteleria.Models;

namespace Pasteleria.Interfaces
{
    public interface ITokenService
    {
        string GenerarToken(Usuarios usuario);
    }
}

