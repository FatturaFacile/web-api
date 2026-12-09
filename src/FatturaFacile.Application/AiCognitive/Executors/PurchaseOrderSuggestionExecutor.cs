// <copyright file="PurchaseOrderSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Creates the draft purchase order of an approved purchase order suggestion through the procurement command the rest of the API
/// uses (Laravel "ErpDraftExecutor", purchase order branch). The order is dated today, expected in 14 days, in the currency of the
/// proposal or the euro, and its lines default to pieces.
/// </summary>
/// <param name="dispatcher">The dispatcher of the draft commands.</param>
/// <param name="clock">The clock.</param>
public sealed class PurchaseOrderSuggestionExecutor(DraftDispatcher dispatcher, IDateTimeProvider clock) : ISuggestionExecutor
{
    /// <summary>The type of the record that is created.</summary>
    public const string EntityType = "purchase_orders";

    /// <summary>The currency of a proposal that states none.</summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>The unit of measure of a line that states none.</summary>
    public const string DefaultUom = "PCS";

    /// <summary>The days between the order and the expected delivery of a proposal that states none.</summary>
    public const int DefaultLeadDays = 14;

    /// <summary>The most lines of an order.</summary>
    public const int MaxLines = 100;

    /// <inheritdoc/>
    public bool Supports(string kind) => string.Equals(kind, SuggestionKinds.PurchaseOrder, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ExecuteCoreAsync(payload, cancellationToken);
    }

    private async Task<SuggestionOutcome> ExecuteCoreAsync(JsonObject payload, CancellationToken cancellationToken)
    {
        var reader = new DraftReader(payload);
        var supplierId = reader.RequiredGuid("supplier_id");
        var currency = reader.Currency("currency");
        var orderDate = reader.Day("order_date");
        var expected = reader.Day("expected_delivery_date");
        var notes = reader.Text("notes", 2000);
        var lines = reader.Lines("lines", "quantity_ordered", MaxLines);
        reader.Complete();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var order = orderDate ?? today;
        IReadOnlyList<PurchaseOrderLineInput> items =
        [
            .. lines.Select(l => new PurchaseOrderLineInput
            {
                Description = l.Description,
                QuantityOrdered = l.Quantity,
                UnitPrice = l.UnitPrice,
                TaxRate = l.TaxRate,
                Uom = l.Uom ?? DefaultUom,
            }),
        ];
        var input = new PurchaseOrderInput
        {
            SupplierId = new Optional<Guid?>(supplierId),
            OrderDate = new Optional<DateOnly?>(order),
            ExpectedDeliveryDate = new Optional<DateOnly?>(expected ?? today.AddDays(DefaultLeadDays)),
            Currency = new Optional<string?>(currency ?? DefaultCurrency),
            Notes = new Optional<string?>(notes),
            Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(items),
        };
        var created = await dispatcher.CreateAsync(new CreateProcurementOrderCommand(input), cancellationToken).ConfigureAwait(false);
        return new SuggestionOutcome(EntityType, created.Id);
    }
}
