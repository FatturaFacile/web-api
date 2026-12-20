// <copyright file="ManualSelfInvoiceGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Esterometro;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Creates a self-invoice from what the user typed (Laravel "SelfInvoiceGeneratorService::createManual"): the type is the one chosen,
/// the lines are the ones sent, the VAT defaults come from the classification.
/// </summary>
/// <param name="classifier">The classifier.</param>
/// <param name="fx">The exchange rates.</param>
/// <param name="writer">The writer of the self-invoices.</param>
/// <param name="finalizer">The builder of the file.</param>
/// <param name="tenants">The company.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ManualSelfInvoiceGenerator(
    SelfInvoiceClassifier classifier,
    SelfInvoiceFx fx,
    SelfInvoiceWriter writer,
    SelfInvoiceFinalizer finalizer,
    SelfInvoiceTenants tenants,
    ITenantCalendar calendar)
{
    private const string Italy = "IT";
    private const string ZeroRateNature = "N2.2";

    /// <summary>Creates the self-invoice and, when asked, validates it and posts the VAT registers.</summary>
    /// <param name="command">What the user typed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The self-invoice.</returns>
    public Task<SelfInvoice> CreateAsync(CreateSelfInvoiceCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CreateCoreAsync(command, cancellationToken);
    }

    private async Task<SelfInvoice> CreateCoreAsync(CreateSelfInvoiceCommand command, CancellationToken cancellationToken)
    {
        var type = command.DocumentType!;
        var sameParty = SelfInvoiceDocumentTypes.IsSameParty(type);
        var country = Italy;
        if (!sameParty && !string.IsNullOrWhiteSpace(command.SupplierCountryCode))
        {
            country = command.SupplierCountryCode.Trim().ToUpperInvariant();
        }

        var supplierName = command.SupplierName ?? string.Empty;
        if (sameParty)
        {
            supplierName = (await tenants.RequireAsync(cancellationToken).ConfigureAwait(false)).Name;
        }

        var nature = command.TransactionNature ?? SelfInvoiceDocumentTypes.DefaultTransactionNature(type);
        var classification = await classifier.ClassifyAsync(
            new ClassificationInput(country, nature) { RegularizationTrigger = command.RegularizationTrigger, OverrideType = type },
            cancellationToken).ConfigureAwait(false);
        var integration = command.IntegrationDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var currency = string.IsNullOrWhiteSpace(command.OriginalCurrency) ? "EUR" : command.OriginalCurrency.Trim().ToUpperInvariant();
        var rate = await fx.ResolveAsync(currency, integration, command.ExchangeRate, cancellationToken).ConfigureAwait(false);

        var lines = new List<SelfInvoiceLineDraft>();
        var net = 0m;
        foreach (var (line, index) in command.Lines!.Select((l, i) => (l, i)))
        {
            var quantity = Math.Max(0.0001m, line.Quantity ?? 1m);
            var unit = line.UnitPriceOriginal ?? 0m;
            var taxable = line.TaxableAmountOriginal ?? Math.Round(quantity * unit, 2, MidpointRounding.AwayFromZero);
            net += taxable;
            var vatRate = line.VatRate ?? classification.DefaultVatRate;
            lines.Add(new SelfInvoiceLineDraft(
                index + 1,
                line.Description!,
                line.TransactionNature ?? nature,
                quantity,
                unit,
                taxable,
                vatRate,
                sameParty ? 0m : line.DeductibilityPercent ?? classification.DefaultDeductibilityPercent)
            {
                VatNature = vatRate == 0m ? line.VatNature ?? ZeroRateNature : null,
                NormativeReference = line.NormativeReference ?? classification.LegalReference,
            });
        }

        var draft = new SelfInvoiceDraft(type, integration, country, classification.SupplierRegion, supplierName, currency, rate, classification.SoggettoEmittente)
        {
            PassiveInvoiceId = command.PassiveInvoiceId,
            SupplierId = command.SupplierId,
            SuggestedDocumentType = classification.SuggestedDocumentType,
            IsTypeOverridden = classification.IsTypeOverridden,
            OverrideReason = command.OverrideReason,
            Warnings = classification.ComplianceWarnings,
            OperationDate = command.OperationDate ?? integration,
            ReceiptDate = command.ReceiptDate ?? integration,
            RegularizationTrigger = command.RegularizationTrigger,
            SupplierVatNumber = sameParty ? null : command.SupplierVatNumber,
            SupplierFiscalCode = sameParty ? null : command.SupplierFiscalCode,
            SupplierAddress = command.SupplierAddress,
            OriginalInvoiceNumber = command.OriginalInvoiceNumber,
            OriginalInvoiceDate = command.OriginalInvoiceDate,
            OriginalSdiIdentifier = command.OriginalSdiIdentifier,
            OriginalNetAmount = Math.Round(net, 2, MidpointRounding.AwayFromZero),
            OriginalVatAmount = 0m,
            OriginalGrossAmount = Math.Round(net, 2, MidpointRounding.AwayFromZero),
            Notes = command.Notes,
        };
        var invoice = await writer.StoreAsync(draft, lines, cancellationToken).ConfigureAwait(false);
        await finalizer.BuildDraftXmlAsync(invoice, command.ValidateAndReconcile, cancellationToken).ConfigureAwait(false);
        if (command.ValidateAndReconcile)
        {
            await finalizer.ValidateAndBuildAsync(invoice, reconcileVat: true, cancellationToken).ConfigureAwait(false);
        }

        return invoice;
    }
}
