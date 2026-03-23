using Wevent.Domain.Enums;
using Wevent.Domain.Models;

namespace Wevent.Domain.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResult> AuthenticateUser(string login, string password);
    Task<AuthResult> RegisterUser(string name, string email, string login, string password, UserRoleEnum role);
}