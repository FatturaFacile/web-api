// <copyright file="ChainSourceResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Reads the document a chain is built from (sales order, quote or contract) and states its net per VAT rate (Laravel
/// "ChainSourceResolver").
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="orderLines">The lines of the orders.</param>
/// <param name="quotes">The sales quotes.</param>
/// <param name="quoteItems">The lines of the quotes.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The companies.</param>
/// <param name="provider">The active company.</param>
public sealed class ChainSourceResolver(
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider provider)
{
    /// <summary>Reads the source of a chain.</summary>
    /// <param name="type">The kind of source, see <see cref="SourceTypes"/>.</param>
    /// <param name="sourceId">The source document.</param>
    /// <param name="contract">The contract, for a contract source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The source does not exist in the company.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The source has nothing to bill or its customer does not exist.</exception>
    public Task<ChainSource> ResolveAsync(string type, Guid sourceId, ContractSpec? contract, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return type switch
        {
            SourceTypes.SalesOrder => OrderAsync(sourceId, cancellationToken),
            SourceTypes.Quote => QuoteAsync(sourceId, cancellationToken),
            _ => ContractAsync(sourceId, contract, cancellationToken),
        };
    }

    private static List<VatBase> Group(IEnumerable<(decimal Rate, decimal Net)> lines)
    {
        var grouped = lines
            .GroupBy(line => DocumentTotalsCalculator.Round(line.Rate))
            .Select(group => new VatBase(group.Key, DocumentTotalsCalculator.Round(group.Sum(line => line.Net))))
            .Where(vatBase => vatBase.Net > 0m)
            .OrderBy(vatBase => vatBase.Rate);
        return [.. grouped];
    }

    private async Task<ChainSource> OrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DownPaymentErrors.SourceNotFound();
        var items = await orderLines.ListAsync(id, cancellationToken).ConfigureAwait(false);
        return await BuildAsync(new SourceHeader(SourceTypes.SalesOrder, id, order.OrderNumber, order.ContactId, order.Currency, order.Id), Group(items.Select(i => (i.TaxRate, i.LineTotal))), lines: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ChainSource> QuoteAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DownPaymentErrors.SourceNotFound();
        var items = await quoteItems.ListAsync(i => i.QuoteId == id && i.IsSelected, cancellationToken).ConfigureAwait(false);
        return await BuildAsync(new SourceHeader(SourceTypes.Quote, id, quote.QuoteNumber, quote.ContactId, quote.Currency, quote.ConvertedToOrderId), Group(items.Select(i => (i.TaxRate, i.LineTotal))), lines: null, cancellationToken).ConfigureAwait(false);
    }

    private Task<ChainSource> ContractAsync(Guid id, ContractSpec? contract, CancellationToken cancellationToken)
    {
        var lines = new List<SupplyLine>();
        foreach (var line in contract?.Lines.Value ?? [])
        {
            lines.Add(new SupplyLine(line.Description.Value ?? string.Empty, DocumentTotalsCalculator.Round(line.VatRate.Value ?? 0m), DocumentTotalsCalculator.Round(line.Net.Value ?? 0m)));
        }

        var customerId = contract?.CustomerId.Value ?? throw DownPaymentErrors.ContractRequiresCustomer();
        var bases = Group(lines.Select(l => (l.VatRate, l.Net)));
        return BuildAsync(new SourceHeader(SourceTypes.Contract, id, contract.Number.Value, customerId, contract.Currency.Value ?? "EUR", OrderId: null), bases, lines, cancellationToken);
    }

    private async Task<ChainSource> BuildAsync(SourceHeader header, List<VatBase> bases, List<SupplyLine>? lines, CancellationToken cancellationToken)
    {
        if (bases.Count == 0)
        {
            throw DownPaymentErrors.SourceHasNothingToBill();
        }

        var contact = await contacts.GetByIdAsync(header.CustomerId, cancellationToken).ConfigureAwait(false) ?? throw DownPaymentErrors.CustomerNotFound();
        var name = contact.DisplayName?.Trim();
        return new ChainSource(header.Type, header.Id, header.Number, header.CustomerId, string.IsNullOrEmpty(name) ? null : name, header.Currency.ToUpperInvariant(), await JurisdictionAsync(cancellationToken).ConfigureAwait(false), header.OrderId, bases, lines);
    }

    /// <summary>Swiss companies bill with MWST and the Swiss deposit rules, every other company with IVA.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jurisdiction.</returns>
    private async Task<string> JurisdictionAsync(CancellationToken cancellationToken)
    {
        var tenant = provider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.Equals(tenant?.Country, "CH", StringComparison.OrdinalIgnoreCase) ? DownPaymentChain.JurisdictionSwitzerland : DownPaymentChain.JurisdictionItaly;
    }

    private sealed record SourceHeader(string Type, Guid Id, string? Number, Guid CustomerId, string Currency, Guid? OrderId);
}
