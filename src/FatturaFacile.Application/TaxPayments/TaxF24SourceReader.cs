// <copyright file="TaxF24SourceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Taxation;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Reads the ERP amounts that are due and not yet in an F24.</summary>
/// <param name="vatSettlements">The VAT settlements.</param>
/// <param name="withholdingSettlements">The withholding settlements.</param>
/// <param name="withholdingLines">The withholding settlement lines.</param>
/// <param name="periods">The payroll periods.</param>
/// <param name="imports">The payroll accounting imports.</param>
/// <param name="f24Lines">The F24 lines.</param>
/// <param name="credits">The credits.</param>
/// <param name="recipientSettlements">The settlements of the withholding recipients.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per ERP source of the F24 lines.")]
public sealed class TaxF24SourceReader(
    IRepository<VatSettlement> vatSettlements,
    IRepository<WithholdingSettlement> withholdingSettlements,
    IRepository<WithholdingSettlementLine> withholdingLines,
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    IRepository<TaxF24Line> f24Lines,
    IRepository<TaxCredit> credits,
    IRepository<RecipientSettlement> recipientSettlements)
{
    private const string Vat = "vat";
    private const string Withholding = "withholding";
    private const string Payroll = "payroll";
    private const string Recipients = "recipients";
    private const string VatCreditCode = "6099";

    /// <summary>Lines of the posted VAT settlements; registers the annual VAT credit.</summary>
    /// <param name="year">The year.</param>
    /// <param name="months">The months of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    internal async Task<List<TaxF24LineInput>> VatLinesAsync(int year, int[] months, CancellationToken cancellationToken)
    {
        var used = await UsedSourcesAsync(Vat, cancellationToken).ConfigureAwait(false);
        var from = new DateOnly(year, months[0], 1);
        var to = new DateOnly(year, months[^1], 1).AddMonths(1).AddDays(-1);
        var found = await vatSettlements.ListAsync(
            s => s.Country == "IT" && s.Status == VatSettlementStatuses.Posted && !s.IsPaid && s.PeriodTo >= from,
            cancellationToken).ConfigureAwait(false);
        var lines = new List<TaxF24LineInput>();
        foreach (var settlement in found.Where(s => s.PeriodTo <= to && !used.Contains(s.Id)).OrderBy(s => s.PeriodTo))
        {
            await RegisterVatCreditAsync(settlement, cancellationToken).ConfigureAwait(false);
            if (settlement.PayableAmount <= 0m)
            {
                continue;
            }

            lines.Add(new TaxF24LineInput
            {
                Section = TaxF24Sections.Erario,
                TaxCode = ItalianVatPeriod.F24TaxCode(settlement.PeriodFrom.ToDateTime(TimeOnly.MinValue), settlement.PeriodTo.ToDateTime(TimeOnly.MinValue)),
                Installment = Two(settlement.PeriodTo.Month),
                ReferenceYear = Text(settlement.PeriodTo.Year),
                DebitAmount = settlement.PayableAmount,
                Source = Vat,
                SourceId = settlement.Id,
            });
        }

        return lines;
    }

    /// <summary>Lines of the calculated withholding settlements.</summary>
    /// <param name="year">The year.</param>
    /// <param name="months">The months of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    internal async Task<List<TaxF24LineInput>> WithholdingLinesAsync(int year, int[] months, CancellationToken cancellationToken)
    {
        var used = await UsedSourcesAsync(Withholding, cancellationToken).ConfigureAwait(false);
        var first = months[0];
        var last = months[^1];
        var found = await withholdingSettlements.ListAsync(
            s => s.Year == year && s.Month >= first && s.Month <= last && s.Status == WithholdingSettlementStatuses.Calculated,
            cancellationToken).ConfigureAwait(false);
        var lines = new List<TaxF24LineInput>();
        foreach (var settlement in found.Where(s => !used.Contains(s.Id)).OrderBy(s => s.Month))
        {
            var id = settlement.Id;
            var rows = await withholdingLines.ListAsync(l => l.WithholdingSettlementId == id && l.F24Code != null, cancellationToken).ConfigureAwait(false);
            lines.AddRange(rows.GroupBy(l => l.F24Code, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => new TaxF24LineInput
            {
                Section = TaxF24Sections.Erario,
                TaxCode = g.Key,
                Installment = Two(settlement.Month),
                ReferenceYear = Text(settlement.Year),
                DebitAmount = g.Sum(l => l.WithheldAmount),
                Source = Withholding,
                SourceId = id,
            }));
        }

        return lines;
    }

    /// <summary>Lines of the posted compensations of the withholding recipients, by payment month.</summary>
    /// <param name="year">The tax year.</param>
    /// <param name="months">The months of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    internal async Task<List<TaxF24LineInput>> RecipientLinesAsync(int year, int[] months, CancellationToken cancellationToken)
    {
        var used = await UsedSourcesAsync(Recipients, cancellationToken).ConfigureAwait(false);
        var found = await recipientSettlements.ListAsync(
            s => s.TaxYear == year && s.Status == RecipientSettlementStatuses.Posted && s.F24DueDate != null,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.Where(s => months.Contains(s.PaymentDate.Month) && !used.Contains(s.Id))
                .OrderBy(s => s.PaymentDate).ThenBy(s => s.Id)
                .SelectMany(s => (JsonSerializer.Deserialize<List<RecipientF24LineDto>>(s.F24Lines ?? "[]") ?? []).Select(line => new TaxF24LineInput
                {
                    Section = line.Section,
                    TaxCode = line.TaxCode,
                    Installment = line.ReferenceMonth,
                    ReferenceYear = Text(line.ReferenceYear),
                    DebitAmount = line.Amount,
                    Source = Recipients,
                    SourceId = s.Id,
                })),
        ];
    }

    /// <summary>Lines of the payroll accounting imports.</summary>
    /// <param name="year">The year.</param>
    /// <param name="months">The months of the period.</param>
    /// <param name="profile">The fiscal profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    internal async Task<List<TaxF24LineInput>> PayrollLinesAsync(int year, int[] months, TaxpayerProfile profile, CancellationToken cancellationToken)
    {
        var used = await UsedSourcesAsync(Payroll, cancellationToken).ConfigureAwait(false);
        var first = months[0];
        var last = months[^1];
        var found = await periods.ListAsync(p => p.Year == year && p.Month >= first && p.Month <= last && p.PaidAt == null, cancellationToken).ConfigureAwait(false);
        var lines = new List<TaxF24LineInput>();
        foreach (var period in found.Where(p => !used.Contains(p.Id)).OrderBy(p => p.Month))
        {
            var periodId = period.Id;
            var rows = await imports.ListAsync(i => i.PayrollPeriodId == periodId, cancellationToken).ConfigureAwait(false);
            if (rows.Count == 0)
            {
                continue;
            }

            var import = rows[0];
            var regional = Math.Round(import.RegionalMunicipalAddizionali / 2m, 2, MidpointRounding.AwayFromZero);
            var common = new TaxF24LineInput { Installment = Two(period.Month), ReferenceYear = Text(year), Source = Payroll, SourceId = periodId };
            TaxF24LineInput[] candidates =
            [
                common with { Section = TaxF24Sections.Erario, TaxCode = "1001", DebitAmount = import.IrpefWithholding },
                common with { Section = TaxF24Sections.Regioni, TaxCode = "3802", DebitAmount = regional },
                common with { Section = TaxF24Sections.ImuAndLocalTaxes, TaxCode = "3848", DebitAmount = import.RegionalMunicipalAddizionali - regional },
                common with
                {
                    Section = TaxF24Sections.Inps,
                    TaxCode = "DM10",
                    DebitAmount = import.InpsEmployeeWithholding + import.InpsEmployerContribution,
                    EntityCode = profile.InpsOfficeCode,
                    ReferenceNumber = profile.InpsMatricola,
                },
            ];
            lines.AddRange(candidates.Where(c => c.DebitAmount > 0m));
        }

        return lines;
    }

    private static string Two(int value) => value.ToString("00", CultureInfo.InvariantCulture);

    private static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);

    private async Task<HashSet<Guid>> UsedSourcesAsync(string source, CancellationToken cancellationToken)
    {
        var rows = await f24Lines.ListAsync(l => l.Source == source && l.SourceId != null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(l => l.SourceId!.Value)];
    }

    private async Task RegisterVatCreditAsync(VatSettlement settlement, CancellationToken cancellationToken)
    {
        var id = settlement.Id;
        if (settlement.NetVatCredit <= 0m || settlement.PeriodTo.Month != 12
            || await credits.AnyAsync(c => c.Source == Vat && c.SourceId == id, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        await credits.AddAsync(
            new TaxCredit
            {
                TaxCode = VatCreditCode,
                CreditType = TaxCreditTypes.VatAnnual,
                CreditYear = settlement.PeriodTo.Year,
                Description = settlement.SettlementPeriod,
                OriginalAmount = Math.Round(settlement.NetVatCredit, 2, MidpointRounding.AwayFromZero),
                Source = Vat,
                SourceId = id,
            },
            cancellationToken).ConfigureAwait(false);
    }
}
