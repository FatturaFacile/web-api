// <copyright file="PurchaseSuggestionConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Writes one draft purchase order per supplier for a set of open suggestions and marks the suggestions as converted (Laravel
/// "PurchaseSuggestionService::convert"). The caller saves the unit of work.
/// </summary>
/// <param name="writer">The purchase order writer.</param>
/// <param name="suggestions">The purchase suggestions.</param>
public sealed class PurchaseSuggestionConverter(PurchaseOrderWriter writer, IRepository<PurchaseSuggestion> suggestions)
{
    /// <summary>
    /// The note written on the orders.
    /// </summary>
    public const string OrderNotes = "Generated from purchase suggestions";

    private const int DefaultLeadDays = 7;

    /// <summary>
    /// Orders the suggestions. Each one must be open and have a supplier.
    /// </summary>
    /// <param name="rows">The suggestions, in the order they were requested.</param>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders that were created, one per supplier.</returns>
    public Task<IReadOnlyList<PurchaseOrder>> ConvertAsync(IReadOnlyList<PurchaseSuggestion> rows, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ConvertCoreAsync(rows, today, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrder>> ConvertCoreAsync(IReadOnlyList<PurchaseSuggestion> rows, DateOnly today, CancellationToken cancellationToken)
    {
        var created = new List<PurchaseOrder>();
        foreach (var group in rows.GroupBy(s => s.SupplierId!.Value))
        {
            var members = group.ToList();
            var input = new PurchaseOrderInput
            {
                SupplierId = new Optional<Guid?>(group.Key),
                OrderDate = new Optional<DateOnly?>(today),
                ExpectedDeliveryDate = new Optional<DateOnly?>(members.Min(s => s.RequiredByDate) ?? today.AddDays(DefaultLeadDays)),
                Notes = new Optional<string?>(OrderNotes),
                Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(
                [
                    .. members.Select(s => new PurchaseOrderLineInput
                    {
                        Description = s.Description,
                        QuantityOrdered = s.Quantity,
                        Uom = s.Uom,
                        UnitPrice = s.UnitPrice,
                        SupplierCatalogId = s.SupplierCatalogId,
                    }),
                ]),
            };
            var order = await writer.CreateAsync(input, cancellationToken).ConfigureAwait(false);
            foreach (var suggestion in members)
            {
                suggestion.Convert(order.Id);
                suggestions.Update(suggestion);
            }

            created.Add(order);
        }

        return created;
    }
}
