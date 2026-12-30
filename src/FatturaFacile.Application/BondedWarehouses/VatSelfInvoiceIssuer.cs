// <copyright file="VatSelfInvoiceIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Issues the TD22 or TD23 self-invoice of an extraction: the company is both transferor and transferee.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="declarations">The declarations of intent.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="translator">The translator.</param>
/// <param name="issuer">The invoice issuer.</param>
public sealed class VatSelfInvoiceIssuer(
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    IRepository<DeclarationOfIntent> declarations,
    ITenantProvider tenantProvider,
    ITranslator translator,
    InvoiceIssuer issuer)
{
    private const string Currency = "EUR";

    /// <summary>Stages the self-invoice; the caller saves it with the register row.</summary>
    /// <param name="command">The extraction.</param>
    /// <param name="vatRatePercent">The VAT rate applied.</param>
    /// <param name="taxableBase">The taxable base.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The self-invoice.</returns>
    public Task<Invoice> IssueAsync(VatExtractionCommand command, decimal vatRatePercent, decimal taxableBase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return IssueCoreAsync(command, vatRatePercent, taxableBase, cancellationToken);
    }

    private static string Fill(string text, IReadOnlyDictionary<string, object?>? parameters) =>
        parameters is null
            ? text
            : parameters.Aggregate(text, (current, pair) => current.Replace(":" + pair.Key, Convert.ToString(pair.Value, CultureInfo.InvariantCulture), StringComparison.Ordinal));

    private async Task<Invoice> IssueCoreAsync(VatExtractionCommand command, decimal vatRatePercent, decimal taxableBase, CancellationToken cancellationToken)
    {
        var contactId = await SelfContactAsync(command.SelfContactId, cancellationToken).ConfigureAwait(false);
        if (command.DeclarationOfIntentId is { } declarationId
            && !await declarations.AnyAsync(d => d.Id == declarationId, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.UnknownReference("declaration_of_intent_id");
        }

        var documentType = VatDepotCalculator.DocumentTypeOf(command.MovementType!);
        var goods = await TextAsync(
            "goodsLine",
            "Extraction from IVA warehouse, lot :lot, quantity :quantity",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["lot"] = command.LotReference ?? "-",
                ["quantity"] = command.Quantity.GetValueOrDefault().ToString("0.####", CultureInfo.InvariantCulture),
            },
            cancellationToken).ConfigureAwait(false);
        var drafts = new List<InvoiceLineDraft>
        {
            new(goods, 1m, command.BaseGoodsValue.GetValueOrDefault(), vatRatePercent) { ProductId = command.ProductId },
        };
        if (command.StorageAndProcessingServicesValue is { } services && services > 0m)
        {
            var description = await TextAsync("servicesLine", "Storage and processing services rendered in the IVA warehouse", parameters: null, cancellationToken).ConfigureAwait(false);
            drafts.Add(new InvoiceLineDraft(description, 1m, services, vatRatePercent));
        }

        var note = await TextAsync(
            "note",
            "Extraction from IVA warehouse (Art. 50-bis DL 331/1993), taxable base :base, document :type.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["base"] = taxableBase.ToString("0.00", CultureInfo.InvariantCulture),
                ["type"] = documentType,
            },
            cancellationToken).ConfigureAwait(false);
        return await issuer.IssueAsync(
            contactId,
            InvoiceTypes.Standard,
            command.MovementDate.GetValueOrDefault(),
            Currency,
            created =>
            {
                created.SetFiscalFlags(Invoice.JurisdictionItaly, splitPayment: false, reverseCharge: false);
                created.SetNotes(command.Notes is null ? note : note + " " + command.Notes);
                created.LinkDeclaration(command.DeclarationOfIntentId);
                created.MarkSelfInvoice(documentType, sourcePassiveInvoiceId: null, vatRatePercent <= 0m ? VatDepotCalculator.ZeroRateNature : null);
            },
            drafts,
            cancellationToken,
            FiscalDocumentTypes.SeriesOf(documentType)).ConfigureAwait(false);
    }

    private async Task<Guid> SelfContactAsync(Guid? selfContactId, CancellationToken cancellationToken)
    {
        if (selfContactId is { } named)
        {
            return await contacts.AnyAsync(c => c.Id == named, cancellationToken).ConfigureAwait(false)
                ? named
                : throw BondedWarehouseErrors.SelfContactMissing();
        }

        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var vat = tenant?.VatNumber;
        if (!string.IsNullOrEmpty(vat))
        {
            var found = await contacts.ListAsync(c => c.VatNumber == vat, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0)
            {
                return found[0].Id;
            }
        }

        throw BondedWarehouseErrors.SelfContactMissing();
    }

    private async Task<string> TextAsync(string key, string english, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync("bondedWarehouses.invoice." + key, locale: null, parameters, cancellationToken).ConfigureAwait(false);
        return text ?? Fill(english, parameters);
    }
}
