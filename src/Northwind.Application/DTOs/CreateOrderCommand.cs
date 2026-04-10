using System.ComponentModel.DataAnnotations;

namespace Northwind.Application.DTOs;

public sealed record CreateOrderCommand(
    [Required(AllowEmptyStrings = false, ErrorMessage = "CustomerId is required.")]
    string CustomerId,
    IReadOnlyList<CreateOrderItemCommand> Items);
