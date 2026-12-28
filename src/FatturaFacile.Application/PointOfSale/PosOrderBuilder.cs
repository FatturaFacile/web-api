// <copyright file="PosOrderBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Everything a cart needs before it is stored: the open shift and its till, the customer and the server-side pricing.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="terminals">The tills.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="vatCodes">The VAT codes.</param>
/// <param name="priceBook">The prices.</param>
/// <param name="sender">The mediator, to create a new customer.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one cart preparation, injected.")]
public sealed class PosOrderBuilder(
    IRepository<PosSession> sessions,
    IRepository<PosTerminal> terminals,
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<LedgerVatCode> vatCodes,
    PosPriceBook priceBook,
    ISender sender)
{
    /// <summary>Checks and prices a cart.</summary>
    /// <param name="input">The cart.</param>
    /// <param name="sessionId">The shift the cart belongs to.</param>
    /// <param name="documentType">The document asked for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The priced cart.</returns>
    public Task<PosOrderDraft> BuildAsync(PosOrderInput input, Guid sessionId, string documentType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return BuildCoreAsync(input, sessionId, documentType, cancellationToken);
    }

    private static FieldRuleViolationException Missing(string field) =>
        new("pos_reference_not_found", field, "The selected record does not exist.");

    private static CreateQuickPosCustomerCommand EmptyCustomer() =>
        new(
            CompanyName: null,
            FirstName: null,
            LastName: null,
            VatNumber: null,
            FiscalCode: null,
            SdiCode: null,
            Pec: null,
            UidNumber: null,
            Email: null,
            Country: null,
            Address: null);

    private async Task<PosOrderDraft> BuildCoreAsync(PosOrderInput input, Guid sessionId, string documentType, CancellationToken cancellationToken)
    {
        // The shift is read before the till: its version guards the counters of the till.
        var session = await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), sessionId);
        if (!string.Equals(session.Status, PosSessionStatuses.Open, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("pos_session_not_open", "The session is not open.");
        }

        var terminal = await terminals.GetByIdAsync(session.PosTerminalId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosTerminal), session.PosTerminalId);
        if (PosDocumentTypes.JurisdictionOf(documentType) is { } required && !string.Equals(required, terminal.Jurisdiction, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(
                "pos_document_not_allowed",
                "This document cannot be issued on this till.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["document"] = documentType, ["jurisdiction"] = terminal.Jurisdiction });
        }

        var customer = await CustomerAsync(input, cancellationToken).ConfigureAwait(false);
        var priceListId = input.PriceListId ?? customer?.PriceListId ?? terminal.PriceListId;
        var lines = await LinesAsync(input.Lines!, priceListId, cancellationToken).ConfigureAwait(false);
        return new PosOrderDraft(session, terminal, customer, documentType, priceListId, lines);
    }

    private async Task<Contact?> CustomerAsync(PosOrderInput input, CancellationToken cancellationToken)
    {
        var id = input.CustomerId;
        if (id is null && input.NewCustomer is { } created && created != EmptyCustomer())
        {
            id = (await sender.Send(created, cancellationToken).ConfigureAwait(false)).Id;
        }

        return id is not { } key
            ? null
            : await contacts.GetByIdAsync(key, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(Contact), key);
    }

    private async Task<IReadOnlyList<PosOrderLine>> LinesAsync(IReadOnlyList<PosOrderLineInput> inputs, Guid? priceListId, CancellationToken cancellationToken)
    {
        var productIds = inputs.Select(l => l.ProductId!.Value).Distinct().ToArray();
        var found = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var codeIds = inputs.Select(l => l.VatRateId).OfType<Guid>().Distinct().ToArray();
        var codes = codeIds.Length == 0
            ? []
            : (await vatCodes.ListAsync(c => codeIds.Contains(c.Id) && c.IsActive, cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var price = await priceBook.LoadAsync(priceListId, productIds, cancellationToken).ConfigureAwait(false);
        var lines = new List<PosOrderLine>(inputs.Count);
        foreach (var input in inputs)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"lines[{lines.Count}]");
            var product = found.GetValueOrDefault(input.ProductId!.Value) ?? throw Missing(field + ".product_id");
            LedgerVatCode? code = null;
            if (input.VatRateId is { } codeId)
            {
                code = codes.GetValueOrDefault(codeId) ?? throw Missing(field + ".vat_rate_id");
            }

            var quantity = Math.Round(input.Quantity!.Value, 4, MidpointRounding.AwayFromZero);
            var unit = Math.Round(input.UnitPriceNet ?? price(product, quantity), 4, MidpointRounding.AwayFromZero);
            var discount = PosTotals.Money(input.DiscountPercent ?? 0m);
            var rate = PosTotals.Money(input.TaxRateOverride ?? code?.TaxRatePercent ?? code?.Rate ?? product.TaxRate);
            var amounts = PosTotals.Line(quantity, unit, discount, rate);
            lines.Add(new PosOrderLine
            {
                ProductId = product.Id,
                VariantId = input.VariantId,
                LotOrSerialId = input.LotOrSerialId,
                Description = string.IsNullOrWhiteSpace(input.Description) ? product.Name : input.Description,
                BarcodeScanned = input.BarcodeScanned,
                Quantity = quantity,
                UnitPriceNet = unit,
                DiscountPercent = discount,
                VatRateId = code?.Id,
                VatRate = rate,
                NetAmount = amounts.Net,
                VatAmount = amounts.Vat,
                LineTotalGross = amounts.Gross,
                Position = lines.Count,
            });
        }

        return lines;
    }
}
