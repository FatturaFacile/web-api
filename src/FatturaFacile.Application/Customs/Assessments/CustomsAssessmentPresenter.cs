// <copyright file="CustomsAssessmentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Finds the decisions of the company and presents them with their ledger state.</summary>
/// <param name="decisions">The decisions.</param>
/// <param name="postings">The postings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsAssessmentPresenter(IRepository<CustomsAssessmentDecision> decisions, IRepository<CustomsLedgerPosting> postings, IMapper mapper)
{
    /// <summary>Gets a decision.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decision.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The company has no such decision.</exception>
    public async Task<CustomsAssessmentDecision> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await decisions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CustomsErrors.AssessmentNotFound();

    /// <summary>Lists the postings of decisions, keyed by decision.</summary>
    /// <param name="ids">The decisions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The postings.</returns>
    public async Task<IReadOnlyDictionary<Guid, CustomsLedgerPosting>> PostingsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.ToList();
        var found = await postings.ListAsync(p => wanted.Contains(p.AssessmentDecisionId), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(p => p.AssessmentDecisionId);
    }

    /// <summary>Presents a decision.</summary>
    /// <param name="decision">The decision.</param>
    /// <param name="posting">Its ledger state.</param>
    /// <returns>The presentation.</returns>
    public CustomsAssessmentDecisionDto Present(CustomsAssessmentDecision decision, CustomsLedgerPosting? posting) =>
        mapper.Map<CustomsAssessmentDecisionDto>(decision) with
        {
            LedgerPosting = posting is null ? null : Present(posting),
        };

    /// <summary>Presents a posting.</summary>
    /// <param name="posting">The posting.</param>
    /// <returns>The presentation.</returns>
    public CustomsLedgerPostingDto Present(CustomsLedgerPosting posting) => mapper.Map<CustomsLedgerPostingDto>(posting);

    /// <summary>Presents a retrieval run.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The presentation.</returns>
    public CustomsRetrievalRunDto Present(CustomsRetrievalRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return mapper.Map<CustomsRetrievalRunDto>(run) with
        {
            Errors = run.Errors is null ? [] : JsonSerializer.Deserialize<List<CustomsRetrievalError>>(run.Errors) ?? [],
        };
    }
}
