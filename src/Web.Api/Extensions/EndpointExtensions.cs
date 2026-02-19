using System.Reflection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Web.Api.Endpoints;

namespace Web.Api.Extensions;

public static class EndpointExtensions
{
    /// <summary>
    /// Registers all implementations of the IEndpoint interface found in the specified assembly as transient services
    /// in the provided IServiceCollection.
    /// </summary>
    /// <remarks>This method scans the specified assembly for non-abstract, non-interface types that implement
    /// IEndpoint and registers them as transient services. It is useful for automatically discovering and registering
    /// endpoint implementations without manual configuration.</remarks>
    /// <param name="services">The IServiceCollection to which the endpoint services will be added.</param>
    /// <param name="assembly">The assembly to scan for types that implement the IEndpoint interface.</param>
    /// <returns>The updated IServiceCollection instance, allowing for method chaining.</returns>
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        ServiceDescriptor[] serviceDescriptors = [.. assembly
            .DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false } &&
                           type.IsAssignableTo(typeof(IEndpoint)))
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))];

        services.TryAddEnumerable(serviceDescriptors);

        return services;
    }

    /// <summary>
    /// Maps all registered endpoints to the specified route group or directly to the application.
    /// </summary>
    /// <remarks>This method retrieves all services implementing the IEndpoint interface from the
    /// application's service provider and maps them to the provided route group or the application itself. Use this
    /// method to modularly organize endpoint registration, especially in larger applications.</remarks>
    /// <param name="app">The web application to which the endpoints will be mapped.</param>
    /// <param name="routeGroupBuilder">An optional route group builder used to organize endpoints under a specific route group. If null, endpoints are
    /// mapped directly to the application.</param>
    /// <returns>The original application builder instance, enabling method chaining.</returns>
    public static IApplicationBuilder MapEndpoints(
        this WebApplication app,
        RouteGroupBuilder? routeGroupBuilder = null)
    {
        IEnumerable<IEndpoint> endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();
        IEndpointRouteBuilder builder = routeGroupBuilder is null ? app : routeGroupBuilder;
        foreach (IEndpoint endpoint in endpoints)
        {
            endpoint.MapEndpoint(builder);
        }

        return app;
    }
}
