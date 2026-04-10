using Microsoft.AspNetCore.Http.HttpResults;
using Northwind.Application.DTOs;
using Northwind.Application.Services;

namespace Northwind.Api.Routes;

internal static class OrderEndpoints
{
    internal static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders");

        // ✅ GET /api/orders — EF Core list path
        group.MapGet("/", async (IOrderService svc, CancellationToken ct) =>
        {
            var orders = await svc.ListAsync(ct);
            return Results.Ok(orders);
        })
        .WithName("GetOrders")
        .Produces<IReadOnlyList<OrderDto>>();

        // ✅ GET /api/orders/{id}
        group.MapGet("/{id:guid}", async (Guid id, IOrderService svc, CancellationToken ct) =>
        {
            var order = await svc.GetByIdAsync(id, ct);
            return order is null ? Results.NotFound() : Results.Ok(order);
        })
        .WithName("GetOrderById")
        .Produces<OrderDto>()
        .Produces(StatusCodes.Status404NotFound);

        // ✅ POST /api/orders — validated, returns 201 + Location
        group.MapPost("/", async (
            CreateOrderCommand command,
            IOrderService svc,
            CancellationToken ct) =>
        {
            var id = await svc.CreateAsync(command, ct);
            return Results.CreatedAtRoute("GetOrderById", new { id }, new { id });
        })
        .WithName("CreateOrder")
        .Produces(StatusCodes.Status201Created)
        .ProducesValidationProblem();

        return app;
    }
}
