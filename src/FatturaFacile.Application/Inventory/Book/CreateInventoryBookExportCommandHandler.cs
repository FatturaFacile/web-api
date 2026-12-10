// <copyright file="CreateInventoryBookExportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Handles <see cref="CreateInventoryBookExportCommand"/> (the legacy "GenerateInventoryBookAction"): builds the book and stores its JSON
/// with the SHA-256 of that JSON.
/// </summary>
/// <param name="builder">The inventory book builder.</param>
/// <param name="exports">The stored exports.</param>
/// <param name="access">The current user.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateInventoryBookExportCommandHandler(
    InventoryBookBuilder builder,
    IRepository<InventoryBookExport> exports,
    InventoryManagerAccess access,
    ITenantProvider tenants,
    IDateTimeProvider clock)
    : IRequestHandler<CreateInventoryBookExportCommand, InventoryBookExportDto>
{
    /// <summary>
    /// The permission that allows exporting the inventory book.
    /// </summary>
    public const string Permission = "inventory.book.export";

    /// <inheritdoc/>
    public Task<InventoryBookExportDto> Handle(CreateInventoryBookExportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryBookExportDto> HandleCoreAsync(CreateInventoryBookExportCommand command, CancellationToken cancellationToken)
    {
        if (!await access.HoldsAsync(Permission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.BookExportNotAllowed();
        }

        var year = command.Year.Value!.Value;
        var book = await builder.BuildAsync(year, command.AsOf.Value, command.WarehouseId.Value, command.RequireClosed.Value ?? false, cancellationToken).ConfigureAwait(false);
        var payload = InventoryBookSerializer.Serialize(book);
        var figures = new InventoryBookFigures(
            book.Rows.Count,
            decimal.Parse(book.Totals.Quantity, CultureInfo.InvariantCulture),
            decimal.Parse(book.Totals.TotalValue, CultureInfo.InvariantCulture),
            decimal.Parse(book.Reconciliation.GlInventoryBalance, CultureInfo.InvariantCulture),
            decimal.Parse(book.Reconciliation.Difference, CultureInfo.InvariantCulture),
            InventoryBookSerializer.SerializeBreakdown(book.Meta.MethodBreakdown));
        var seal = new InventoryBookSeal(payload, InventoryBookSerializer.Checksum(payload), access.UserId, clock.UtcNow);
        var export = new InventoryBookExport(year, DateOnly.ParseExact(book.Meta.AsOf, "yyyy-MM-dd", CultureInfo.InvariantCulture), command.WarehouseId.Value, figures, seal);
        export.AssignCompany(tenants.TenantId);
        await exports.AddAsync(export, cancellationToken).ConfigureAwait(false);
        return InventoryBookExportDto.From(export);
    }
}
