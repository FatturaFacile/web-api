// <copyright file="TaxF24Writer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Writes delegations and their lines: reference numbering, line replacement with the credit reservations and the recomputed totals. The
/// caller saves.
/// </summary>
/// <param name="delegations">The delegations.</param>
/// <param name="lines">The lines.</param>
/// <param name="counters">The reference counters.</param>
/// <param name="reservations">The credits.</param>
/// <param name="profiles">The fiscal profile.</param>
public sealed class TaxF24Writer(
    IRepository<TaxF24Delegation> delegations,
    IRepository<TaxF24Line> lines,
    IRepository<TaxF24Counter> counters,
    TaxCreditReservations reservations,
    TaxpayerProfiles profiles)
{
    /// <summary>Recomputes the totals, the net balance and the channel from the lines.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="requestedChannel">The requested channel; <see langword="null"/> keeps the current one.</param>
    public static void Total(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows, string? requestedChannel)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(rows);
        delegation.SectionSubtotals = JsonSerializer.Serialize(TaxF24Rules.Subtotals(rows));
        delegation.TotalDebit = rows.Sum(l => l.DebitAmount);
        delegation.TotalCreditOffset = rows.Sum(l => l.CreditAmount);
        delegation.FinalNetBalance = delegation.TotalDebit - delegation.TotalCreditOffset;
        delegation.TransmissionChannel = TaxF24Rules.ResolveChannel(rows, requestedChannel ?? delegation.TransmissionChannel);
    }

    /// <summary>Copies a stored line into an input, so that it can be written again.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The input.</returns>
    public static TaxF24LineInput ToInput(TaxF24Line line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new TaxF24LineInput
        {
            Section = line.Section,
            TaxCode = line.TaxCode,
            EntityCode = line.EntityCode,
            Installment = line.Installment,
            ReferenceNumber = line.ReferenceNumber,
            ReferenceYear = line.ReferenceYear,
            DebitAmount = line.DebitAmount,
            CreditAmount = line.CreditAmount,
            Source = line.Source,
            SourceId = line.SourceId,
            TaxCreditId = line.TaxCreditId,
            RavvedimentoReferenceId = line.RavvedimentoReferenceId,
        };
    }

    /// <summary>Adds a delegation whose header defaults to the fiscal profile.</summary>
    /// <param name="fiscalCode">The fiscal code that replaces the one of the profile.</param>
    /// <param name="dueDate">The payment due date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new delegation.</returns>
    public Task<TaxF24Delegation> CreateAsync(string? fiscalCode, DateOnly dueDate, CancellationToken cancellationToken) =>
        CreateCoreAsync(fiscalCode, dueDate, cancellationToken);

    /// <summary>Replaces the lines of a delegation, moving the credit reservations.</summary>
    /// <param name="delegationId">The delegation.</param>
    /// <param name="current">The stored lines.</param>
    /// <param name="inputs">The new lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored rows.</returns>
    public Task<IReadOnlyList<TaxF24Line>> ReplaceAsync(Guid delegationId, IReadOnlyList<TaxF24Line> current, IReadOnlyList<TaxF24LineInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(inputs);
        return ReplaceCoreAsync(delegationId, current, inputs, cancellationToken);
    }

    private static TaxF24Line ToLine(Guid delegationId, TaxF24LineInput input, int position) => new()
    {
        DelegationId = delegationId,
        Section = input.Section!,
        TaxCode = input.TaxCode!,
        EntityCode = input.EntityCode,
        Installment = input.Installment,
        ReferenceNumber = input.ReferenceNumber,
        ReferenceYear = input.ReferenceYear,
        DebitAmount = Math.Round(input.DebitAmount ?? 0m, 2, MidpointRounding.AwayFromZero),
        CreditAmount = Math.Round(input.CreditAmount ?? 0m, 2, MidpointRounding.AwayFromZero),
        Source = input.Source ?? "manual",
        SourceId = input.SourceId,
        TaxCreditId = input.TaxCreditId,
        RavvedimentoReferenceId = input.RavvedimentoReferenceId,
        Position = position,
    };

    private async Task<TaxF24Delegation> CreateCoreAsync(string? fiscalCode, DateOnly dueDate, CancellationToken cancellationToken)
    {
        var profile = await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var code = fiscalCode ?? profile.FiscalCode;
        if (string.IsNullOrEmpty(code))
        {
            throw TaxPaymentErrors.ProfileMissing();
        }

        var delegation = new TaxF24Delegation
        {
            Reference = await NextReferenceAsync(dueDate.Year, cancellationToken).ConfigureAwait(false),
            PaymentDueDate = dueDate,
            TaxpayerFiscalCode = code.ToUpperInvariant(),
            VatNumber = profile.VatNumber,
            TaxpayerName = profile.TaxpayerName,
        };
        await delegations.AddAsync(delegation, cancellationToken).ConfigureAwait(false);
        return delegation;
    }

    private async Task<string> NextReferenceAsync(int year, CancellationToken cancellationToken)
    {
        var found = await counters.ListAsync(c => c.Year == year, cancellationToken).ConfigureAwait(false);
        var counter = found.Count == 0 ? null : await counters.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
        if (counter is null)
        {
            counter = new TaxF24Counter { Year = year };
            await counters.AddAsync(counter, cancellationToken).ConfigureAwait(false);
        }

        counter.LastNumber++;
        return string.Create(CultureInfo.InvariantCulture, $"F24-{year}-{counter.LastNumber:0000}");
    }

    private async Task<IReadOnlyList<TaxF24Line>> ReplaceCoreAsync(Guid delegationId, IReadOnlyList<TaxF24Line> current, IReadOnlyList<TaxF24LineInput> inputs, CancellationToken cancellationToken)
    {
        await reservations.ReleaseAsync(current, cancellationToken).ConfigureAwait(false);
        foreach (var line in current)
        {
            lines.Remove(line);
        }

        IReadOnlyList<TaxF24Line> rows = [.. inputs.Select((input, position) => ToLine(delegationId, input, position))];
        await reservations.ReserveAsync(rows, cancellationToken).ConfigureAwait(false);
        foreach (var line in rows)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        return rows;
    }
}
