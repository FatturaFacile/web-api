// <copyright file="GetInventoryBookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Handles <see cref="GetInventoryBookQuery"/>.
/// </summary>
/// <param name="builder">The inventory book builder.</param>
public sealed class GetInventoryBookQueryHandler(InventoryBookBuilder builder) : IRequestHandler<GetInventoryBookQuery, InventoryBookDto>
{
    /// <inheritdoc/>
    public Task<InventoryBookDto> Handle(GetInventoryBookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(request.Year.Value!.Value, request.AsOf.Value, request.WarehouseId.Value, request.RequireClosed.Value ?? false, cancellationToken);
    }
}
