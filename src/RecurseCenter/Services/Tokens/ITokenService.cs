using System.Threading.Tasks;
using RecurseCenter.Models.Tokens;

namespace RecurseCenter.Services.Tokens;

public interface ITokenService
{
    /// <summary>
    /// Create a personal access token using basic authentication
    /// </summary>
    Task<TokenCreateResponse> Create(TokenCreateParams parameters);
}
