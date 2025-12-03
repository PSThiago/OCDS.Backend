using Microsoft.AspNetCore.Http;

namespace FluxoCaixa.OCDS.Application.Security
{
    public interface ICurrentUserService
    {
        string GetCurrentUser();
    }

    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        public string GetCurrentUser()
        {
            return httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "system";
        }
    }
}