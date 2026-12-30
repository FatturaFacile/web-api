// <copyright file="TaxF24Compiler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Compiles the periodic F24 from the ERP (Laravel "F24CompilerService"): posted VAT settlements, calculated withholding settlements and
/// the payroll accounting imports and the posted compensations of the withholding recipients. A source that already sits in an F24 is never
/// taken twice; available credits are offset unless the overdue tax rolls forbid it.
/// </summary>
/// <param name="reader">The ERP sources.</param>
/// <param name="offsetter">The credit offsets.</param>
/// <param name="store">The delegations.</param>
/// <param name="writer">The delegation writer.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TaxF24Compiler(
    TaxF24SourceReader reader,
    TaxF24CreditOffsetter offsetter,
    TaxF24Store store,
    TaxF24Writer writer,
    TaxF24LedgerPoster poster,
    TaxpayerProfiles profiles,
    IUnitOfWork unitOfWork)
{
    /// <summary>The month period type.</summary>
    public const string Month = "month";

    /// <summary>The quarter period type.</summary>
    public const string Quarter = "quarter";

    private const string Vat = "vat";
    private const string Withholding = "withholding";
    private const string Recipients = "recipients";
    private const string Payroll = "payroll";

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
                Vat => await reader.VatLinesAsync(year, months, cancellationToken).ConfigureAwait(false),
                Withholding => await reader.WithholdingLinesAsync(year, months, cancellationToken).ConfigureAwait(false),
                Recipients => await reader.RecipientLinesAsync(year, months, cancellationToken).ConfigureAwait(false),
                Payroll => await reader.PayrollLinesAsync(year, months, profile, cancellationToken).ConfigureAwait(false),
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
                lines.AddRange(await offsetter.OffsetLinesAsync(lines.Sum(l => l.DebitAmount ?? 0m), cancellationToken).ConfigureAwait(false));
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
}
