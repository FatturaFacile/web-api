// <copyright file="PassiveSelfInvoiceGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Generates the self-invoice of a supplier invoice (Laravel "SelfInvoiceGeneratorService::generateFromPassiveInvoice"): the lines of
/// the supplier invoice become the lines of the self-invoice, with the VAT and the deductibility of the matching rule.
/// </summary>
/// <param name="invoices">The self-invoices.</param>
/// <param name="loader">The loader of the supplier invoices.</param>
/// <param name="classifier">The classifier.</param>
/// <param name="fx">The exchange rates.</param>
/// <param name="writer">The writer of the self-invoices.</param>
/// <param name="finalizer">The builder of the file.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class PassiveSelfInvoiceGenerator(
    IRepository<SelfInvoice> invoices,
    PassiveInvoiceSourceLoader loader,
    SelfInvoiceClassifier classifier,
    SelfInvoiceFx fx,
    SelfInvoiceWriter writer,
    SelfInvoiceFinalizer finalizer,
    ITenantCalendar calendar)
{
    private const string ZeroRateNature = "N2.2";
    private const string FallbackSupplierName = "Fornitore Estero";

    /// <summary>Generates the self-invoice.</summary>
    /// <param name="command">The supplier invoice and the options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The self-invoice.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The supplier invoice has a self-invoice already.</exception>
    public Task<SelfInvoice> GenerateAsync(GenerateSelfInvoiceFromPassiveCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return GenerateCoreAsync(command, cancellationToken);
    }

    private static string SupplierName(Contact? supplier)
    {
        if (!string.IsNullOrWhiteSpace(supplier?.CompanyName))
        {
            return supplier.CompanyName;
        }

        var person = $"{supplier?.FirstName} {supplier?.LastName}".Trim();
        return person.Length > 0 ? person : FallbackSupplierName;
    }

    private static SupplierAddressDto? AddressOf(ContactAddress? address) =>
        address is null ? null : new SupplierAddressDto($"{address.Street} {address.HouseNumber}".Trim(), address.PostalCode, address.City, address.StateCanton);

    private static List<SelfInvoiceLineDraft> LinesOf(PassiveInvoiceSource source, ClassificationResultDto classification, GenerateSelfInvoiceFromPassiveCommand command)
    {
        var vatRate = command.VatRate ?? classification.DefaultVatRate;
        var deductibility = command.DeductibilityPercent ?? classification.DefaultDeductibilityPercent;
        var vatNature = vatRate == 0m ? classification.DefaultVatNature ?? ZeroRateNature : null;
        if (source.Lines.Count == 0)
        {
            var taxable = Math.Round(source.Invoice.TotalNet, 2, MidpointRounding.AwayFromZero);
            return
            [
                new SelfInvoiceLineDraft(1, $"Integrazione fattura {source.Invoice.InvoiceNumber}", classification.TransactionNature, 1m, taxable, taxable, vatRate, deductibility)
                {
                    SourceVatNature = classification.SourceVatNature,
                    VatNature = vatNature,
                    NormativeReference = classification.LegalReference,
                },
            ];
        }

        List<SelfInvoiceLineDraft> drafts = [];
        foreach (var (line, index) in source.Lines.Select((line, index) => (line, index)))
        {
            var quantity = Math.Max(0.0001m, line.Quantity ?? 1m);
            drafts.Add(new SelfInvoiceLineDraft(
                index + 1,
                string.IsNullOrEmpty(line.Description) ? string.Create(CultureInfo.InvariantCulture, $"Item #{index}") : line.Description,
                classification.TransactionNature,
                quantity,
                line.UnitPrice,
                Math.Round(line.LineTotal, 2, MidpointRounding.AwayFromZero),
                vatRate,
                deductibility)
            {
                PassiveInvoiceLineId = line.Id,
                SourceVatNature = line.VatNature,
                VatNature = vatNature,
                NormativeReference = classification.LegalReference,
            });
        }

        return drafts;
    }

    private async Task<SelfInvoice> GenerateCoreAsync(GenerateSelfInvoiceFromPassiveCommand command, CancellationToken cancellationToken)
    {
        var source = await loader.LoadAsync(command.PassiveInvoiceId, cancellationToken).ConfigureAwait(false);
        var passive = source.Invoice;
        if (!command.AllowDuplicate
            && await invoices.AnyAsync(i => i.PassiveInvoiceId == passive.Id && i.Status != SelfInvoiceStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
        {
            throw EsterometroErrors.DuplicateSelfInvoice(passive.Id);
        }

        var classification = await classifier.ClassifyPassiveInvoiceAsync(passive, command.DocumentType, command.TransactionNature, command.RegularizationTrigger, cancellationToken).ConfigureAwait(false);
        var type = classification.DocumentType ?? throw EsterometroErrors.InvalidStateTransition("PASSIVE_INVOICE", "NO_SELF_INVOICE_REQUIRED");
        var integration = command.IntegrationDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var currency = string.IsNullOrWhiteSpace(passive.Currency) ? "EUR" : passive.Currency.Trim().ToUpperInvariant();
        var rate = await fx.ResolveAsync(currency, integration, command.ExchangeRate, cancellationToken).ConfigureAwait(false);
        var supplier = source.Supplier;
        var draft = new SelfInvoiceDraft(type, integration, classification.SupplierCountryCode, classification.SupplierRegion, SupplierName(supplier), currency, rate, classification.SoggettoEmittente)
        {
            PassiveInvoiceId = passive.Id,
            SupplierId = supplier?.Id,
            SuggestedDocumentType = classification.SuggestedDocumentType,
            IsTypeOverridden = classification.IsTypeOverridden,
            OverrideReason = command.OverrideReason,
            Warnings = classification.ComplianceWarnings,
            OperationDate = passive.Date,
            ReceiptDate = passive.Date,
            RegularizationTrigger = command.RegularizationTrigger,
            SupplierVatNumber = supplier?.VatNumber,
            SupplierFiscalCode = supplier?.FiscalCode,
            SupplierAddress = AddressOf(source.Address),
            OriginalInvoiceNumber = passive.InvoiceNumber,
            OriginalInvoiceDate = passive.Date,
            OriginalSdiIdentifier = passive.SdiFileName,
            OriginalNetAmount = passive.TotalNet,
            OriginalVatAmount = passive.TotalTax,
            OriginalGrossAmount = passive.TotalAmount,
            Notes = command.Notes,
        };
        var invoice = await writer.StoreAsync(draft, LinesOf(source, classification, command), cancellationToken).ConfigureAwait(false);
        await finalizer.BuildDraftXmlAsync(invoice, command.ValidateAndReconcile, cancellationToken).ConfigureAwait(false);
        if (command.ValidateAndReconcile)
        {
            await finalizer.ValidateAndBuildAsync(invoice, reconcileVat: true, cancellationToken).ConfigureAwait(false);
        }

        return invoice;
    }
}
