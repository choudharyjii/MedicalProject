using PharmaPath.Data.Domain;
using PharmaPath.Data.Repositories;
using PharmaPath.Service.DataModel;
using System.DirectoryServices;

namespace PharmaPath.Service.Services
{
    public interface ILdapAuthenticatorService
    {
    }

    public class LdapAuthenticatorService : ILdapAuthenticatorService
    {
        private const string DisplayNameAttribute = "DisplayName";
        private const string SAMAccountNameAttribute = "SAMAccountName";
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;

        public LdapAuthenticatorService(IUserRepository userRepository, IUserService userService)
        {
            _userRepository = userRepository;
            _userService = userService;
        }

    }
}
