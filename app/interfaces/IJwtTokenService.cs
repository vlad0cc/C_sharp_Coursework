using SimpleEDMS.model;

namespace SimpleEDMS.interfaces;

public interface IJwtTokenService
{
    AuthToken CreateToken(Worker worker);
}
