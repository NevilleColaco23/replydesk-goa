using ReplyDesk.Application.Businesses;

namespace ReplyDesk.Api.Endpoints;

public static class BusinessEndpoints
{
    public static void MapBusinessEndpoints(this IEndpointRouteBuilder app) =>
        app.MapGet("/api/businesses/{businessId}", async (
            string businessId, IBusinessRepository businesses, CancellationToken cancellationToken) =>
            await businesses.FindAsync(businessId, cancellationToken) is { } business
                ? Results.Ok(business)
                : Results.NotFound());
}
