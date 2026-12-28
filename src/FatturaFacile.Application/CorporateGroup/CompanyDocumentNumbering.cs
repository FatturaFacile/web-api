// <copyright file="CompanyDocumentNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Numbers the documents a company owns: every company has its own counters by series and year.</summary>
/// <param name="sequences">The counters.</param>
public sealed class CompanyDocumentNumbering(IRepository<CompanyDocumentSequence> sequences)
{
    private readonly Dictionary<(Guid Company, string Series, int Year), CompanyDocumentSequence> _touched = [];

    /// <summary>Takes the next number, such as "ICSI-2026-00001"; the caller saves it within its transaction.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="series">The series.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextAsync(Guid companyId, string series, int year, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(series);
        var key = (companyId, series, year);
        if (!_touched.TryGetValue(key, out var sequence))
        {
            var stored = await sequences.ListAsync(s => s.CompanyId == companyId && s.SeriesCode == series && s.Year == year, cancellationToken).ConfigureAwait(false);
            sequence = stored.Count == 0 ? null : await sequences.GetByIdAsync(stored[0].Id, cancellationToken).ConfigureAwait(false);
            if (sequence is null)
            {
                sequence = new CompanyDocumentSequence { CompanyId = companyId, SeriesCode = series, Year = year };
                await sequences.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
            }

            _touched[key] = sequence;
        }

        sequence.LastNumber++;
        return string.Create(CultureInfo.InvariantCulture, $"{series}-{year}-{sequence.LastNumber.ToString(CultureInfo.InvariantCulture).PadLeft(CompanyDocumentSequence.Padding, '0')}");
    }
}
