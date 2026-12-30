// <copyright file="TaxCreditReservations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Finds the credits of the company and keeps their reserved amount: a credit is reserved by the F24 lines that use it and released when
/// those lines change or the delegation is deleted. The caller saves.
/// </summary>
/// <param name="credits">The credits.</param>
public sealed class TaxCreditReservations(IRepository<TaxCredit> credits)
{
    /// <summary>Gets a credit of the company.</summary>
    /// <param name="id">The credit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked credit.</returns>
    public Task<TaxCredit> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>Reserves the offset amounts of lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReserveAsync(IEnumerable<TaxF24Line> lines, CancellationToken cancellationToken) => ReserveCoreAsync(lines, cancellationToken);

    /// <summary>Releases the offset amounts of lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReleaseAsync(IEnumerable<TaxF24Line> lines, CancellationToken cancellationToken) => ReleaseCoreAsync(lines, cancellationToken);

    private static List<(Guid Credit, decimal Amount)> Usage(IEnumerable<TaxF24Line> lines)
    {
        var offsets = lines.Where(l => l.TaxCreditId is not null && l.CreditAmount > 0);
        return [.. offsets.GroupBy(l => l.TaxCreditId!.Value).Select(g => (g.Key, g.Sum(l => l.CreditAmount)))];
    }

    private async Task<TaxCredit> RequireCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var credit = await credits.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return credit is { IsDeleted: false } ? credit : throw TaxPaymentErrors.CreditNotFound();
    }

    private async Task ReserveCoreAsync(IEnumerable<TaxF24Line> lines, CancellationToken cancellationToken)
    {
        foreach (var (id, amount) in Usage(lines))
        {
            var credit = await RequireCoreAsync(id, cancellationToken).ConfigureAwait(false);
            var available = credit.OriginalAmount - credit.UsedAmount;
            if (amount > available)
            {
                throw TaxPaymentErrors.CreditInsufficient(amount, available);
            }

            credit.UsedAmount += amount;
        }
    }

    private async Task ReleaseCoreAsync(IEnumerable<TaxF24Line> lines, CancellationToken cancellationToken)
    {
        foreach (var (id, amount) in Usage(lines))
        {
            var credit = await credits.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (credit is { IsDeleted: false })
            {
                credit.UsedAmount = Math.Max(0m, credit.UsedAmount - amount);
            }
        }
    }
}
