// <copyright file="CreditLineDrawing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Draws and frees the bank credit lines; the changes are saved by the unit of work.</summary>
/// <param name="lines">The credit lines.</param>
public sealed class CreditLineDrawing(IRepository<BankCreditLine> lines)
{
    /// <summary>Draws an amount.</summary>
    /// <param name="line">The line.</param>
    /// <param name="amount">The amount.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The data does not allow the operation.</exception>
    public void Reserve(BankCreditLine line, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(line);
        var used = line.UtilizedAmount + amount;
        if (used > line.GrantedLimitAmount)
        {
            throw CollectionErrors.CreditLineExceeded(line.GrantedLimitAmount - line.UtilizedAmount, amount);
        }

        Apply(line, used);
    }

    /// <summary>Frees an amount.</summary>
    /// <param name="lineId">The line.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the line is changed.</returns>
    public async Task ReleaseAsync(Guid? lineId, decimal amount, CancellationToken cancellationToken)
    {
        if (lineId is { } id && amount > 0m && await lines.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } line)
        {
            Apply(line, Math.Max(0m, line.UtilizedAmount - amount));
        }
    }

    private void Apply(BankCreditLine line, decimal used)
    {
        line.UtilizedAmount = used;
        line.AvailableAmount = line.GrantedLimitAmount - used;
        lines.Update(line);
    }
}
