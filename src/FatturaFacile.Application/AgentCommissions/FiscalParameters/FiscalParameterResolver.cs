// <copyright file="FiscalParameterResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Reads the configurable fiscal parameters (Enasarco rates, ceilings and floors, FIRR brackets, withholding, VAT). Nothing is
/// hardcoded in the calculators: the seeder ships the statutory defaults (no tenant) and a company may override any of them.
/// Resolution order: the company row beats the default, a row of the mandate beats a row for any mandate, and the latest year
/// not after the requested one wins.
/// </summary>
/// <param name="parameters">The fiscal parameters.</param>
public sealed class FiscalParameterResolver(IRepository<FiscalParameter> parameters)
{
    /// <summary>The code of the problem of a parameter that is not configured (the PHP exception has the default code "refused").</summary>
    public const string MissingCode = "refused";

    /// <summary>Finds the parameter that applies.</summary>
    /// <param name="code">The code.</param>
    /// <param name="mandate">The Enasarco mandate of the agent, or <see langword="null"/>.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameter, or <see langword="null"/> when none applies.</returns>
    public async Task<FiscalParameter?> FindAsync(string code, string? mandate, int year, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        var rows = await parameters.ListAsync(p => p.Code == code, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(p => (p.MandateType is null || string.Equals(p.MandateType, mandate, StringComparison.Ordinal)) && (p.Year is null || p.Year <= year))
            .OrderByDescending(p => p.TenantId is null ? 0 : 1)
            .ThenByDescending(p => p.MandateType is null ? 0 : 1)
            .ThenByDescending(p => p.Year ?? 0)
            .ThenBy(p => p.Id.ToString(), StringComparer.Ordinal)
            .FirstOrDefault();
    }

    /// <summary>Gets the numeric value of the parameter that applies.</summary>
    /// <param name="code">The code.</param>
    /// <param name="mandate">The Enasarco mandate of the agent, or <see langword="null"/>.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value, or <see langword="null"/> when no parameter applies or it holds no value.</returns>
    public async Task<decimal?> ValueOrNullAsync(string code, string? mandate, int year, CancellationToken cancellationToken) =>
        (await FindAsync(code, mandate, year, cancellationToken).ConfigureAwait(false))?.Value;

    /// <summary>Gets the numeric value of the parameter that applies, which must exist (Laravel "FiscalParameterResolver::value").</summary>
    /// <param name="code">The code.</param>
    /// <param name="mandate">The Enasarco mandate of the agent, or <see langword="null"/>.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">No parameter applies or it holds no value.</exception>
    public async Task<decimal> RequireValueAsync(string code, string? mandate, int year, CancellationToken cancellationToken) =>
        await ValueOrNullAsync(code, mandate, year, cancellationToken).ConfigureAwait(false)
        ?? throw new BusinessRuleViolationException(
            MissingCode,
            $"Fiscal parameter [{code}] is not configured for {year.ToString(CultureInfo.InvariantCulture)}.");

    /// <summary>Gets the brackets of the parameter that applies (the FIRR scale), ordered as stored.</summary>
    /// <param name="code">The code.</param>
    /// <param name="mandate">The Enasarco mandate of the agent, or <see langword="null"/>.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The brackets; none when no parameter applies or its payload is empty.</returns>
    public async Task<IReadOnlyList<FirrBracket>> BracketsAsync(string code, string? mandate, int year, CancellationToken cancellationToken)
    {
        var payload = (await FindAsync(code, mandate, year, cancellationToken).ConfigureAwait(false))?.Payload;
        var brackets = new List<FirrBracket>();
        if (payload is { ValueKind: JsonValueKind.Array } array)
        {
            for (var index = 0; index < array.GetArrayLength(); index++)
            {
                brackets.Add(FirrBracket.From(array[index]));
            }
        }

        return brackets;
    }
}
