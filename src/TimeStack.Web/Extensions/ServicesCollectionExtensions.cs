using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using TimeStack.Application.Common.Abstractions;
using TimeStack.Web.Auth;

namespace TimeStack.Web.Extensions;

/// <summary>
/// Provides extension methods for registering TimeStack web services.
/// </summary>
/// <remarks>The Auth0 configuration must include Domain, ClientId, and ClientSecret values.</remarks>
public static class ServicesCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers HTTP context access, the current user service, and authentication.
        /// </summary>
        /// <param name="configuration">The configuration containing the Auth0 settings.</param>
        /// <returns>The service collection with the web services registered.</returns>
        public IServiceCollection AddTimeStackWeb(IConfiguration configuration)
        {
            return services
                .AddHttpContextAccessor()
                .AddAuthentication(configuration.GetSection(Auth0Options.SectionName))
                .AddAuthorization();
        }

        /// <summary>
        /// Configures Auth0 authentication from the specified configuration section.
        /// </summary>
        /// <param name="authSection">
        /// The configuration section containing the Auth0 domain, client ID, and client secret.
        /// </param>
        /// <returns>The service collection with Auth0 authentication configured.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the Auth0 domain, client ID, or client secret is missing or whitespace.
        /// </exception>
        private IServiceCollection AddAuthentication(IConfigurationSection authSection)
        {
            var domain = authSection["Domain"];
            var clientId = authSection["ClientId"];
            var clientSecret = authSection["ClientSecret"];

            if (string.IsNullOrWhiteSpace(domain)
                || string.IsNullOrWhiteSpace(clientId)
                || string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new InvalidOperationException("Authentication provider configuration is missing.");
            }

            services.AddAuth0WebAppAuthentication
            (options =>
                {
                    options.Domain = domain;
                    options.ClientId = clientId;
                    options.ClientSecret = clientSecret;
                    options.OpenIdConnectEvents = new OpenIdConnectEvents
                    {
                        OnTokenValidated = Auth0Events.OnTokenValidated
                    };
                }
            );

            return services;
        }

        private IServiceCollection AddAuthorization()
        {
            var authBuilder = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            ;
            services.AddAuthorization
            (options =>
                {
                    options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole("Admin"));
                    options.AddPolicy(Policies.AdminOrEditor, policy => policy.RequireRole("Admin", "Editor"));
                }
            );
            return services;
        }
    }
}