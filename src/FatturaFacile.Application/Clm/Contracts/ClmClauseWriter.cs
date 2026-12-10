// <copyright file="ClmClauseWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Builds the clauses of a contract from templates and from the clauses a form sends.
/// </summary>
/// <param name="templates">The clause templates.</param>
/// <param name="clauses">The contract clauses.</param>
public sealed class ClmClauseWriter(IRepository<ClmClauseTemplate> templates, IRepository<ClmContractClause> clauses)
{
    /// <summary>Reads the clauses a form sends.</summary>
    /// <param name="inputs">The clauses.</param>
    /// <param name="firstPosition">The position of the first clause.</param>
    /// <param name="customByDefault">Whether a clause counts as written for the contract when the form does not say.</param>
    /// <returns>The clause contents.</returns>
    public static IReadOnlyList<ClmClauseValues> FromInputs(IReadOnlyList<ClmClauseInput> inputs, int firstPosition, bool customByDefault)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var values = new List<ClmClauseValues>(inputs.Count);
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var position = firstPosition + index;
            values.Add(new ClmClauseValues(
                input.ClauseTemplateId.Value,
                input.ClauseCode.Value ?? ("CUSTOM-" + position.ToString(CultureInfo.InvariantCulture)),
                input.Category.Value!,
                input.Title.Value!,
                input.Body.Value!,
                input.IsOnerousArt1341.Value ?? false,
                input.IsCustomOverride.Value ?? customByDefault,
                ClauseVersion: 1,
                position));
        }

        return values;
    }

    /// <summary>Clones the templates into clauses, in library order, in the language of the request.</summary>
    /// <param name="templateIds">The templates; unknown identifiers are ignored.</param>
    /// <param name="firstPosition">The position of the first clause.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The clause contents.</returns>
    public Task<IReadOnlyList<ClmClauseValues>> FromTemplatesAsync(IReadOnlyList<Guid> templateIds, int firstPosition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(templateIds);
        return FromTemplatesCoreAsync(templateIds, firstPosition, cancellationToken);
    }

    /// <summary>Adds clauses to a contract.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="values">The clause contents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the clauses are added.</returns>
    public Task AddAsync(Guid contractId, IReadOnlyList<ClmClauseValues> values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        return AddCoreAsync(contractId, values, cancellationToken);
    }

    /// <summary>Deletes the clauses of a contract (a soft delete).</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the clauses are marked deleted.</returns>
    public async Task ClearAsync(Guid contractId, CancellationToken cancellationToken)
    {
        foreach (var clause in await clauses.ListAsync(c => c.ContractId == contractId, cancellationToken).ConfigureAwait(false))
        {
            clauses.Remove(clause);
        }
    }

    private async Task<IReadOnlyList<ClmClauseValues>> FromTemplatesCoreAsync(IReadOnlyList<Guid> templateIds, int firstPosition, CancellationToken cancellationToken)
    {
        if (templateIds.Count == 0)
        {
            return [];
        }

        var locale = ClmJson.CurrentLocale;
        var rows = (await templates.ListAsync(t => templateIds.Contains(t.Id), cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.SortOrder)
            .ToList();
        var values = new List<ClmClauseValues>(rows.Count);
        for (var index = 0; index < rows.Count; index++)
        {
            var template = rows[index];
            values.Add(new ClmClauseValues(
                template.Id,
                template.Code,
                template.Category,
                ClmJson.Localize(ClmJson.ParseMap(template.TitleTranslations), template.Title, locale),
                ClmJson.Localize(ClmJson.ParseMap(template.BodyTranslations), template.Body, locale),
                template.IsOnerousArt1341,
                IsCustomOverride: false,
                template.Version,
                firstPosition + index));
        }

        return values;
    }

    private async Task AddCoreAsync(Guid contractId, IReadOnlyList<ClmClauseValues> values, CancellationToken cancellationToken)
    {
        foreach (var value in values)
        {
            await clauses.AddAsync(new ClmContractClause(contractId, value), cancellationToken).ConfigureAwait(false);
        }
    }
}
