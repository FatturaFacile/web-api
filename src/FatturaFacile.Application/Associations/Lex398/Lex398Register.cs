// <copyright file="Lex398Register.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Reads the register of Law 398/1991 and the legal parameters of its years.</summary>
/// <param name="entries">The entries.</param>
/// <param name="settings">The settings.</param>
/// <param name="parameters">The legal parameters.</param>
public sealed class Lex398Register(
    IRepository<AssociationLex398Entry> entries,
    IRepository<AssociationSetting> settings,
    IRepository<AssociationLegalParameter> parameters)
{
    /// <summary>The parameter of the ceiling of commercial income.</summary>
    public const string Ceiling = "l398.commercial_income_ceiling";

    /// <summary>The parameter of the warning share of the ceiling.</summary>
    public const string WarningPercent = "l398.warning_percent";

    /// <summary>The parameter of the flat-rate VAT deduction share.</summary>
    public const string FlatDeductionPercent = "l398.vat_flat_deduction_percent";

    /// <summary>Maps an entry.</summary>
    /// <param name="row">The entry.</param>
    /// <returns>The view.</returns>
    public static Lex398EntryDto ToDto(AssociationLex398Entry row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new Lex398EntryDto(row.Id, row.EntryDate, row.DocumentNumber, row.Counterparty, row.Description, row.TaxableAmount, row.VatRate, row.VatAmount, row.TotalAmount, row.SourceType, row.SourceId, row.CreatedAt);
    }

    /// <summary>Whether the company opted for the regime.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public async Task<bool> EnabledAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 && rows[0].Lex398Enabled;
    }

    /// <summary>Refuses the write when the company did not opt for the regime.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The regime is not enabled.</exception>
    public async Task EnsureEnabledAsync(CancellationToken cancellationToken)
    {
        if (!await EnabledAsync(cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.RuleViolation("association_finance.lex398_disabled", "The regime of Law 398/1991 is not enabled.");
        }
    }

    /// <summary>The entries of a year, by date and number.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    public async Task<IReadOnlyList<AssociationLex398Entry>> EntriesAsync(int year, CancellationToken cancellationToken)
    {
        if (year is < 1 or > 9999)
        {
            return [];
        }

        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var rows = await entries.ListAsync(e => e.EntryDate >= first && e.EntryDate <= last, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(e => e.EntryDate).ThenBy(e => e.DocumentNumber, StringComparer.Ordinal)];
    }

    /// <summary>A legal parameter of a year; the company's own value wins over the shared one.</summary>
    /// <param name="code">The parameter code.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value and its source, or nulls.</returns>
    public async Task<(decimal? Value, string? Source)> ParameterAsync(string code, int year, CancellationToken cancellationToken)
    {
        var rows = await parameters.ListAsync(p => p.Code == code && p.Year == year, cancellationToken).ConfigureAwait(false);
        var row = rows.OrderByDescending(p => p.TenantId.HasValue).FirstOrDefault();
        return row is not null && decimal.TryParse(row.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? (value, row.SourceReference)
            : (null, row?.SourceReference);
    }
}
