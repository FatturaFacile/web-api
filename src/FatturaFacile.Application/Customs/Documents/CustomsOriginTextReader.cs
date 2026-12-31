// <copyright file="CustomsOriginTextReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>Works out the preferential origin declarations of an invoice.</summary>
/// <param name="invoiceLines">The invoice lines.</param>
/// <param name="agreements">The free trade agreements.</param>
public sealed class CustomsOriginTextReader(IRepository<InvoiceItem> invoiceLines, IRepository<FreeTradeAgreement> agreements)
{
    /// <summary>Reads the texts in both languages of a pair.</summary>
    /// <param name="context">The data of the document.</param>
    /// <param name="invoice">The linked invoice.</param>
    /// <param name="contact">The contact of the invoice, if found.</param>
    /// <param name="pair">The language pair.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The texts, none when the goods do not qualify.</returns>
    public Task<IReadOnlyList<string>> ReadAsync(CustomsDocumentContext context, Invoice invoice, Contact? contact, string pair, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(pair);
        return ReadCoreAsync(context, invoice, contact, pair, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> ReadCoreAsync(CustomsDocumentContext context, Invoice invoice, Contact? contact, string pair, CancellationToken cancellationToken)
    {
        var invoiceId = invoice.Id;
        var lines = await invoiceLines.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        var active = await agreements.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        var evaluation = CustomsOriginRules.Evaluate(new CustomsOriginInput(invoice, lines, context.Tenant, contact?.Country, active, AuthorizationOverride: null));
        var (first, second) = CustomsDocumentLabels.Pairs[pair];
        return [.. new[] { first, second }.Select(language => CustomsOriginRules.Declaration(evaluation, language)).OfType<string>()];
    }
}
