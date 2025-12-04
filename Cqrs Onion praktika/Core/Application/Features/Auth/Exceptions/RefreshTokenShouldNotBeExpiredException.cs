using Application.Bases;

namespace Application.Features.Auth.Exceptions
{
    public class RefreshTokenShouldNotBeExpiredException : BaseException
    {
        public RefreshTokenShouldNotBeExpiredException() : base("Your session has expired. Please log in again.") { }
    }
}
