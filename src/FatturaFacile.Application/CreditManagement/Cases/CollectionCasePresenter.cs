// <copyright file="CollectionCasePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.CreditManagement.Disputes;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.CreditManagement.Promises;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Builds the answers of the collection cases, with the name of the customer and, for a single case, everything it holds.</summary>
/// <param name="invoices">The invoices of the cases.</param>
/// <param name="actions">The actions done on the cases.</param>
/// <param name="promises">The promises to pay.</param>
/// <param name="disputes">The disputes.</param>
/// <param name="strategies">The dunning strategies.</param>
/// <param name="strategyPresenter">The answer builder of the strategies.</param>
/// <param name="source">The customer reader.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one presenter, injected.")]
public sealed class CollectionCasePresenter(
    IRepository<CreditCaseInvoice> invoices,
    IRepository<CreditCollectionAction> actions,
    IRepository<CreditPromiseToPay> promises,
    IRepository<CreditDispute> disputes,
    IRepository<CreditDunningStrategy> strategies,
    DunningStrategyPresenter strategyPresenter,
    CustomerScoringSource source,
    IMapper mapper)
{
    /// <summary>Builds the answers of cases for a list: the name of the customer, without the invoices, actions, promises and disputes.</summary>
    /// <param name="items">The cases.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cases in the same order.</returns>
    public Task<IReadOnlyList<CollectionCaseDto>> ListAsync(IReadOnlyCollection<CreditCollectionCase> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ListCoreAsync(items, cancellationToken);
    }

    /// <summary>Builds the answer of a case with its invoices, strategy, actions, promises and disputes.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with everything it holds.</returns>
    public Task<CollectionCaseDto> DetailAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        return DetailCoreAsync(collectionCase, cancellationToken);
    }

    private async Task<IReadOnlyList<CollectionCaseDto>> ListCoreAsync(IReadOnlyCollection<CreditCollectionCase> items, CancellationToken cancellationToken)
    {
        var names = await source.NamesAsync([.. items.Select(c => c.CustomerId).Distinct()], cancellationToken).ConfigureAwait(false);
        return [.. items.Select(c => mapper.Map<CollectionCaseDto>(c) with { CustomerName = names.GetValueOrDefault(c.CustomerId) })];
    }

    private async Task<CollectionCaseDto> DetailCoreAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        var caseId = collectionCase.Id;
        var names = await source.NamesAsync([collectionCase.CustomerId], cancellationToken).ConfigureAwait(false);
        var name = names.GetValueOrDefault(collectionCase.CustomerId);
        var rows = await invoices.ListAsync(i => i.CaseId == caseId, cancellationToken).ConfigureAwait(false);
        var done = await actions.ListAsync(a => a.CaseId == caseId, cancellationToken).ConfigureAwait(false);
        var promised = await promises.ListAsync(p => p.CaseId == caseId, cancellationToken).ConfigureAwait(false);
        var disputed = await disputes.ListAsync(d => d.CaseId == caseId, cancellationToken).ConfigureAwait(false);
        DunningStrategyDto? strategy = null;
        if (collectionCase.StrategyId is { } strategyId && await strategies.GetByIdAsync(strategyId, cancellationToken).ConfigureAwait(false) is { } found)
        {
            strategy = await strategyPresenter.PresentAsync(found, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<CollectionCaseDto>(collectionCase) with
        {
            CustomerName = name,
            Strategy = strategy,
            Invoices = mapper.Map<List<CaseInvoiceDto>>(rows.OrderBy(i => i.DueOn).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal).ToList()),
            Actions = mapper.Map<List<CaseActionDto>>(done.OrderBy(a => a.PerformedOn).ThenBy(a => a.CreatedAt).ToList()),
            Promises = mapper.Map<List<PromiseToPayDto>>(promised.OrderBy(p => p.PromisedOn).ToList()),
            Disputes = [.. disputed.OrderBy(d => d.CreatedAt).Select(d => mapper.Map<DisputeDto>(d) with { CustomerName = name })],
        };
    }
}
