using Articles.Abstractions.Enums;
using Microsoft.AspNetCore.Builder;

namespace Blocks.Security;

public static class Extentions
{
    public static TBuilder RequirRoleAuthorization<TBuilder>(this TBuilder builder, params string[] roles)
        where TBuilder : IEndpointConventionBuilder
        => builder.RequireAuthorization(policy => policy.RequireRole(roles));

    public static TBuilder RequirRoleAuthorization<TBuilder>(this TBuilder builder, params UserRoleType[] roles)
        where TBuilder : IEndpointConventionBuilder
        => builder.RequireAuthorization(policy => policy.RequireRole(string.Join(",", roles)));
}
