// <copyright file="ExportDiscountListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="ExportDiscountListQuery"/> (Laravel "BillPrinter::listPdf" and "listCsv").</summary>
/// <param name="reader">The reader.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The current company.</param>
public sealed class ExportDiscountListQueryHandler(
    DiscountListReader reader,
    ITranslator translator,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
    : IRequestHandler<ExportDiscountListQuery, ScanFile>
{
    /// <inheritdoc/>
    public Task<ScanFile> Handle(ExportDiscountListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal value) => value.ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', '\'');

    private static string Plain(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Day(DateOnly date) => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static byte[] Csv(DiscountListDto list)
    {
        List<IReadOnlyList<string>> rows =
        [
            ["list_number", "list_type", "presentation_date", "protocol_number", "effect_number", "effect_type", "drawee", "due_date", "nominal_amount", "bank_days", "interest_amount", "commission_amount", "net_amount", "currency"],
        ];
        foreach (var i in list.Items ?? [])
        {
            rows.Add(
            [
                list.ListNumber, list.ListType, Iso(list.PresentationDate), i.ProtocolNumber ?? string.Empty, i.EffectNumber ?? string.Empty,
                i.EffectType ?? string.Empty, i.DraweeName ?? string.Empty, Iso(i.DueDate), Plain(i.NominalAmount),
                i.BankDays.ToString(CultureInfo.InvariantCulture), Plain(i.InterestAmount), Plain(i.CommissionAmount), Plain(i.NetAmount), list.Currency,
            ]);
        }

        return CsvDocument.ToBytes(rows);
    }

    private async Task<byte[]> PdfAsync(DiscountListDto list, string? language, CancellationToken cancellationToken)
    {
        var locale = language switch
        {
            "de" => LocaleCode.GermanSwitzerland,
            "fr" => LocaleCode.FrenchSwitzerland,
            "en" => LocaleCode.English,
            _ => LocaleCode.ItalianSwitzerland,
        };
        async Task<string> T(string key) =>
            await translator.TranslateAsync("bills_portfolio.list_form." + key, locale, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key;

        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        List<string> lines =
        [
            tenant?.LegalName ?? string.Empty,
            await T("bank").ConfigureAwait(false) + ": " + list.Bank?.BankName + " " + list.Bank?.Iban,
            await T("date").ConfigureAwait(false) + ": " + Day(list.PresentationDate),
        ];
        if (list.ValueDate is { } value)
        {
            lines.Add(await T("value_date").ConfigureAwait(false) + ": " + Day(value));
        }

        var nominal = await T("nominal").ConfigureAwait(false);
        var days = await T("days").ConfigureAwait(false);
        var interest = await T("interest").ConfigureAwait(false);
        var commission = await T("commission").ConfigureAwait(false);
        var net = await T("net").ConfigureAwait(false);
        var due = await T("due").ConfigureAwait(false);
        foreach (var item in list.Items ?? [])
        {
            lines.Add(string.Empty);
            lines.Add(item.ProtocolNumber + " - " + item.EffectNumber + " - " + item.DraweeName + " - " + due + " " + Day(item.DueDate));
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"{nominal} {Money(item.NominalAmount)} | {days} {item.BankDays} | {interest} {Money(item.InterestAmount)} | {commission} {Money(item.CommissionAmount)} | {net} {Money(item.NetAmount)}"));
        }

        lines.Add(string.Empty);
        var total = await T("total").ConfigureAwait(false);
        lines.Add(total + " (" + list.EffectsCount.ToString(CultureInfo.InvariantCulture) + ") " + list.Currency);
        lines.Add($"{nominal} {Money(list.TotalNominalAmount)} | {days} {Money(list.AverageBankDays)} | {interest} {Money(list.DiscountInterestAmount)} | {commission} {Money(list.CollectionCommissionAmount)} | {net} {Money(list.NetProceedsAmount)}");
        lines.Add(string.Empty);
        lines.Add(await T("signature_company").ConfigureAwait(false) + ": ____________________");
        lines.Add(string.Empty);
        lines.Add(await T("signature_bank").ConfigureAwait(false) + ": ____________________");
        return SimplePdfWriter.Write(await T("title_" + list.ListType).ConfigureAwait(false) + " " + list.ListNumber, lines);
    }

    private async Task<ScanFile> HandleCoreAsync(ExportDiscountListQuery request, CancellationToken cancellationToken)
    {
        var list = await reader.DetailAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return request.Pdf
            ? new ScanFile(list.ListNumber + ".pdf", "application/pdf", await PdfAsync(list, request.Language, cancellationToken).ConfigureAwait(false))
            : new ScanFile(list.ListNumber + ".csv", "text/csv; charset=utf-8", Csv(list));
    }
}
