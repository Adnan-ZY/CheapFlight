using Template.Core.Entities;

namespace Template.Application.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}