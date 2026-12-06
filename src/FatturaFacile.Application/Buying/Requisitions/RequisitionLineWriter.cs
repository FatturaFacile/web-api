// <copyright file="RequisitionLineWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Replaces the lines of a requisition and computes the estimated total (Laravel "RequisitionLineWriteSupport").
/// </summary>
/// <param name="lines">The line repository.</param>
/// <param name="resolver">The catalog item resolver.</param>
/// <param name="catalogs">The supplier catalogue entries (a line may only name an entry of the tenant).</param>
/// <param name="suppliers">The suppliers (a line may only suggest a supplier of the tenant).</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RequisitionLineWriter(
    IRepository<PurchaseRequisitionLine> lines,
    ICatalogItemResolver resolver,
    IRepository<SupplierCatalog> catalogs,
    IRepository<Supplier> suppliers,
    ITenantProvider tenants)
{
    /// <summary>
    /// Lists the lines of a requisition in order.
    /// </summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<PurchaseRequisitionLine>> ListAsync(Guid requisitionId, CancellationToken cancellationToken) =>
        [.. (await lines.ListAsync(l => l.PurchaseRequisitionId == requisitionId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber)];

    /// <summary>
    /// Replaces the stored lines with the supplied ones.
    /// </summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="inputs">The validated lines.</param>
    /// <param name="legacy">Whether the legacy line shape is used.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The estimated total.</returns>
    /// <exception cref="ValidationException">A catalog item, supplier catalogue entry or supplier is unknown or a description is missing.</exception>
    public Task<decimal> ReplaceAsync(PurchaseRequisition requisition, IReadOnlyList<RequisitionLineInput> inputs, bool legacy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        ArgumentNullException.ThrowIfNull(inputs);
        return ReplaceCoreAsync(requisition, inputs, legacy, cancellationToken);
    }

    private static ValidationException Failure(int index, string field, string message) =>
        new([new ValidationFailure("lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + field, message)]);

    private async Task EnsureOwnedAsync(RequisitionLineInput input, int index, CancellationToken cancellationToken)
    {
        if (input.SupplierCatalogId is { } catalogId && await catalogs.GetByIdAsync(catalogId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw Failure(index, "supplier_catalog_id", "The selected supplier catalog id is invalid.");
        }

        if (input.SuggestedSupplierId is { } supplierId && await suppliers.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw Failure(index, "suggested_supplier_id", "The selected suggested supplier id is invalid.");
        }
    }

    private async Task<decimal> ReplaceCoreAsync(PurchaseRequisition requisition, IReadOnlyList<RequisitionLineInput> inputs, bool legacy, CancellationToken cancellationToken)
    {
        foreach (var stale in await lines.ListAsync(l => l.PurchaseRequisitionId == requisition.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(stale);
        }

        var total = 0m;
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            await EnsureOwnedAsync(input, index, cancellationToken).ConfigureAwait(false);
            var itemType = input.ItemType ?? (input.CatalogItemId is not null ? RequisitionLineStatuses.CatalogItem : RequisitionLineStatuses.FreeText);
            var resolved = input.CatalogItemId is { } itemId && !legacy
                ? await resolver.ResolveAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw Failure(index, "catalog_item_id", "The selected catalog item was not found.")
                : null;
            var description = !string.IsNullOrWhiteSpace(input.Description) ? input.Description.Trim() : resolved?.Description;
            if (string.IsNullOrWhiteSpace(description))
            {
                throw Failure(index, "description", "The description is required.");
            }

            var quantity = Math.Round(input.Quantity!.Value, 4, MidpointRounding.AwayFromZero);
            var unitPrice = Math.Round(input.EstimatedUnitPrice ?? resolved?.EstimatedUnitPrice ?? 0m, 4, MidpointRounding.AwayFromZero);
            var lineTotal = Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
            total += lineTotal;
            var line = new PurchaseRequisitionLine(requisition.Id, index + 1, description, quantity);
            line.AssignTenant(requisition.TenantId ?? tenants.TenantId);
            line.SetDetails(new RequisitionLineDetails(
                itemType,
                input.CatalogItemId,
                input.SupplierCatalogId ?? resolved?.SupplierCatalogId,
                input.SuggestedSupplierId ?? resolved?.SuggestedSupplierId,
                !string.IsNullOrWhiteSpace(input.UnitOfMeasure) ? input.UnitOfMeasure.Trim() : resolved?.UnitOfMeasure ?? "PCS",
                unitPrice,
                lineTotal,
                input.CostCenterId,
                input.ProjectId));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
