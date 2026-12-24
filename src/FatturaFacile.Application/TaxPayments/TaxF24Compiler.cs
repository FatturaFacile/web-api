// <copyright file="TaxF24Compiler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Application.Taxation;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Compiles the periodic F24 from the ERP (Laravel "F24CompilerService"): posted VAT settlements, calculated withholding settlements and
/// the payroll accounting imports. A source that already sits in an F24 is never taken twice; available credits are offset unless the
/// overdue tax rolls forbid it. The withholdings of the recipients module are not available yet, so that source adds no line.
/// </summary>
/// <param name="vatSettlements">The VAT settlements.</param>
/// <param name="withholdingSettlements">The withholding settlements.</param>
/// <param name="withholdingLines">The withholding settlement lines.</param>
/// <param name="periods">The payroll periods.</param>
/// <param name="imports">The payroll accounting imports.</param>
/// <param name="f24Lines">The F24 lines.</param>
/// <param name="credits">The credits.</param>
/// <param name="store">The delegations.</param>
/// <param name="writer">The delegation writer.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class TaxF24Compiler(
    IRepository<VatSettlement> vatSettlements,
    IRepository<WithholdingSettlement> withholdingSettlements,
    IRepository<WithholdingSettlementLine> withholdingLines,
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    IRepository<TaxF24Line> f24Lines,
    IRepository<TaxCredit> credits,
    TaxF24Store store,
    TaxF24Writer writer,
    TaxF24LedgerPoster poster,
    TaxpayerProfiles profiles,
    IUnitOfWork unitOfWork,
    TimeProvider time)
{
    /// <summary>The month period type.</summary>
    public const string Month = "month";

    /// <summary>The quarter period type.</summary>
    public const string Quarter = "quarter";

    private const string Vat = "vat";
    private const string Withholding = "withholding";
    private const string Recipients = "recipients";
    private const string Payroll = "payroll";
    private const string VatCreditCode = "6099";

    /// <summary>Gets the period types.</summary>
    public static IReadOnlyList<string> PeriodTypes { get; } = [Month, Quarter];

    /// <summary>Gets the ERP sources.</summary>
    public static IReadOnlyList<string> Sources { get; } = [Vat, Withholding, Recipients, Payroll];

    /// <summary>Compiles, stores and posts a delegation.</summary>
    /// <param name="request">The validated request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegation and the warnings.</returns>
    public Task<TaxF24CompilationDto> CompileAsync(CompileTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CompileCoreAsync(request, cancellationToken);
    }

    private static string Two(int value) => value.ToString("00", CultureInfo.InvariantCulture);

    private static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);

    private async Task<TaxF24CompilationDto> CompileCoreAsync(CompileTaxF24Command request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var period = request.Period!.Value;
        int[] months = string.Equals(request.PeriodType, Quarter, StringComparison.Ordinal)
            ? [((period - 1) * 3) + 1, ((period - 1) * 3) + 2, ((period - 1) * 3) + 3]
            : [period];
        var sources = request.Sources!.Distinct(StringComparer.Ordinal).ToList();
        var profile = await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var lines = new List<TaxF24LineInput>();
        foreach (var source in sources)
        {
            lines.AddRange(source switch
            {
                Vat => await VatLinesAsync(year, months, cancellationToken).ConfigureAwait(false),
                Withholding => await WithholdingLinesAsync(year, months, cancellationToken).ConfigureAwait(false),
                Payroll => await PayrollLinesAsync(year, months, profile, cancellationToken).ConfigureAwait(false),
                _ => [],
            });
        }

        // The annual VAT credits found above are kept even when there is nothing to pay.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            throw TaxPaymentErrors.NothingToCompile();
        }

        var dueDate = request.PaymentDueDate ?? new DateOnly(year, months[^1], 1).AddMonths(1).AddDays(15);
        var model = request.ModelType ?? TaxF24ModelTypes.Ordinario;
        var warnings = new List<string>();
        if (request.ApplyCredits && TaxF24ModelTypes.AllowsOffsets(model))
        {
            if (profile.OverdueTaxRollsAmount > TaxF24Rules.OverdueRollsThreshold)
            {
                warnings.Add("F24_OFFSET_BLOCKED_OVERDUE_ROLLS");
            }
            else
            {
                lines.AddRange(await OffsetLinesAsync(lines.Sum(l => l.DebitAmount ?? 0m), cancellationToken).ConfigureAwait(false));
            }
        }

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        var delegation = await writer.CreateAsync(fiscalCode: null, dueDate, cancellationToken).ConfigureAwait(false);
        delegation.ModelType = model;
        delegation.BankAccountId = request.BankAccountId;
        delegation.CompileSources = JsonSerializer.Serialize(sources);
        var rows = await writer.ReplaceAsync(delegation.Id, [], lines, cancellationToken).ConfigureAwait(false);
        TaxF24Writer.Total(delegation, rows, requestedChannel: null);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        delegation.AccountingJournalEntryId = await poster.PostAccrualAsync(delegation, rows, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return new TaxF24CompilationDto(store.Present(delegation, rows), warnings);
    }

    private async Task<HashSet<Guid>> UsedSourcesAsync(string source, CancellationToken cancellationToken)
    {
        var rows = await f24Lines.ListAsync(l => l.Source == source && l.SourceId != null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(l => l.SourceId!.Value)];
    }

    private async Task<List<TaxF24LineInput>> VatLinesAsync(int year, int[] months, CancellationToken cancellationToken)
    {
        var used = await UsedSourcesAsync(Vat, cancellationToken).ConfigureAwait(false);
        var from = new DateOnly(year, months[0], 1);
        var to = new DateOnly(year, months[^1], 1).AddMonths(1).AddDays(-1);
        var found = await vatSettlements.ListAsync(
            s => s.Country == "IT" && s.Status == VatSettlementStatuses.Posted && !s.IsPaid && s.PeriodTo >= from && s.PeriodTo <= to,
            cancellationToken).ConfigureAwait(false);
        var lines = new List<TaxF24LineInput>();
        foreach (var settlement in found.Where(s => !used.Contains(s.Id)).OrderBy(s => s.PeriodTo))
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

    private async Task<List<TaxF24LineInput>> WithholdingLinesAsync(int year, int[] months, CancellationToken cancellationToken)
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
            lines.AddRange(rows.GroupBy(l => l.F24Code!, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => new TaxF24LineInput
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

    private async Task<List<TaxF24LineInput>> PayrollLinesAsync(int year, int[] months, TaxpayerProfile profile, CancellationToken cancellationToken)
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

    /// <summary>Credit rows that offset the debit of the compiled lines, oldest credit first.</summary>
    private async Task<List<TaxF24LineInput>> OffsetLinesAsync(decimal remaining, CancellationToken cancellationToken)
    {
        var day = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var available = await credits.ListAsync(
            c => (c.AvailableFrom == null || c.AvailableFrom <= day) && (c.ExpiresOn == null || c.ExpiresOn >= day),
            cancellationToken).ConfigureAwait(false);
        var catalog = await store.CatalogAsync(cancellationToken).ConfigureAwait(false);
        var offsets = new List<TaxF24LineInput>();
        foreach (var credit in available.OrderBy(c => c.CreditYear).ThenBy(c => c.TaxCode, StringComparer.Ordinal))
        {
            var residual = credit.OriginalAmount - credit.UsedAmount;
            if (remaining <= 0m)
            {
                break;
            }

            if (!catalog.TryGetValue(credit.TaxCode, out var entry) || !entry.AllowedCredit || residual <= 0m)
            {
                continue;
            }

            var use = Math.Min(residual, remaining);
            remaining -= use;
            offsets.Add(new TaxF24LineInput
            {
                Section = entry.Section,
                TaxCode = credit.TaxCode,
                ReferenceYear = Text(credit.CreditYear),
                CreditAmount = use,
                Source = "credit",
                SourceId = credit.Id,
                TaxCreditId = credit.Id,
            });
        }

        return offsets;
    }
}
