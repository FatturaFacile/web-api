// <copyright file="CreateInventoryLandedCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Handles <see cref="CreateInventoryLandedCostCommand"/> (the legacy "CreateLandedCostDocumentAction"): the cost is allocated once to
/// prove that the draft can be applied, then the numbered draft and its receipts are stored.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="links">The receipts of the documents.</param>
/// <param name="allocator">The allocation engine.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="access">The permission gate.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateInventoryLandedCostCommandHandler(
    IRepository<InventoryLandedCostDocument> documents,
    IRepository<InventoryLandedCostReceipt> links,
    InventoryLandedCostAllocator allocator,
    InventoryLandedCostReader reader,
    InventoryLandedCostAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateInventoryLandedCostCommand, InventoryLandedCostDocumentDto>
{
    /// <inheritdoc />
    public Task<InventoryLandedCostDocumentDto> Handle(CreateInventoryLandedCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryLandedCostDocumentDto> HandleCoreAsync(CreateInventoryLandedCostCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var receipts = await allocator.ResolveReceiptsAsync(command.ReceiptIds.Value, command.PurchaseOrderIds.Value, cancellationToken).ConfigureAwait(false);
        var rate = command.ExchangeRate.Value ?? 1m;
        var amount = InventoryMath.Amount(command.TotalAmount.Value!.Value);
        var preview = await allocator.AllocateAsync(command.AllocationKey.Value!, InventoryMath.Amount(amount * rate), receipts, cancellationToken).ConfigureAwait(false);

        var date = command.DocumentDate.Value!.Value;
        var document = new InventoryLandedCostDocument(
            await NextNumberAsync(date.Year, cancellationToken).ConfigureAwait(false),
            command.CostType.Value!,
            command.AllocationKey.Value!,
            command.Currency.Value!.ToUpperInvariant(),
            rate,
            amount,
            date);
        document.AssignTenant(tenants.TenantId);
        document.Describe(command.SupplierInvoiceId.Value, command.Notes.Value);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        foreach (var receipt in receipts)
        {
            var link = new InventoryLandedCostReceipt(document.Id, receipt);
            link.AssignTenant(tenants.TenantId);
            await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([document], preview, cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<string> NextNumberAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"LC-{year}-");
        var last = (await documents.ListAsync(d => d.Number.StartsWith(prefix), cancellationToken).ConfigureAwait(false))
            .Select(d => d.Number)
            .Where(n => !n.EndsWith("-R", StringComparison.Ordinal))
            .Select(n => int.TryParse(n.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var sequence) ? sequence : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (last + 1).ToString("D5", CultureInfo.InvariantCulture);
    }
}
