// <copyright file="ClmContractNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Generates the sequential contract numbers of a company and a year ("CTR-2026-0001").
/// </summary>
/// <param name="contracts">The contracts.</param>
public sealed class ClmContractNumbers(IRepository<ClmContractAgreement> contracts)
{
    private const string Prefix = "CTR-";
    private const int SequenceDigits = 4;

    /// <summary>Gets the next number of the year of a date.</summary>
    /// <param name="effectiveDate">The effective date of the contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number after the highest one of that year.</returns>
    public async Task<string> NextAsync(DateOnly effectiveDate, CancellationToken cancellationToken)
    {
        var yearPrefix = Prefix + effectiveDate.Year.ToString("D4", CultureInfo.InvariantCulture) + "-";
        var numbers = await contracts.ListAsync(c => c.ContractNumber.StartsWith(yearPrefix), cancellationToken).ConfigureAwait(false);
        var highest = numbers
            .Select(c => int.TryParse(c.ContractNumber.AsSpan(yearPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var sequence) ? sequence : 0)
            .DefaultIfEmpty(0)
            .Max();
        return yearPrefix + (highest + 1).ToString("D" + SequenceDigits.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
    }
}
