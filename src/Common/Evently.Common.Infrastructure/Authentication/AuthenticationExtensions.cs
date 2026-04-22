using Microsoft.Extensions.DependencyInjection;

namespace Evently.Common.Infrastructure.Authentication;

public static class AuthenticationExtensions
{
    public static void AddAuthenticationInternal(this IServiceCollection services)
    {
        services.AddAuthorization();

        services.AddAuthentication().AddJwtBearer();

        services.ConfigureOptions<JwtBearerConfigurationOptions>();
        
        services.AddHttpContextAccessor();
        
    }
}
