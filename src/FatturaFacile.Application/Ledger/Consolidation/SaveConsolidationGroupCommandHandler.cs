// <copyright file="SaveConsolidationGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="SaveConsolidationGroupCommand"/>: a new group starts from the defaults of the vocabulary and a change only touches
/// the fields that were sent.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="groups">The group repository.</param>
public sealed class SaveConsolidationGroupCommandHandler(ConsolidationGroupStore store, IRepository<ConsolidationGroup> groups)
    : IRequestHandler<SaveConsolidationGroupCommand, ConsolidationGroupDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationGroupDto> Handle(SaveConsolidationGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Pick(Optional<string?> sent, string current) => sent.Value ?? current;

    private static void Apply(ConsolidationGroup group, SaveConsolidationGroupCommand command)
    {
        if (command.Name.Value is { } name)
        {
            group.Rename(name);
        }

        if (command.GroupCurrency.Value is { } currency)
        {
            group.ChangeCurrency(currency);
        }

        group.SetAccountCodes(
            Pick(command.TranslationReserveCode, group.TranslationReserveCode),
            Pick(command.ConsolidationDifferenceCode, group.ConsolidationDifferenceCode),
            Pick(command.EquityMethodResultCode, group.EquityMethodResultCode),
            Pick(command.EquityMethodReserveCode, group.EquityMethodReserveCode));
        group.SetPolicies(
            Pick(command.EliminationDifferencePolicy, group.EliminationDifferencePolicy),
            Pick(command.GoodwillMethod, group.GoodwillMethod),
            Pick(command.FairValueFirstYearRule, group.FairValueFirstYearRule),
            Pick(command.GoodwillTranslation, group.GoodwillTranslation),
            Pick(command.NegativeGoodwillTreatment, group.NegativeGoodwillTreatment));
        group.SetGoodwillAmortisationYears(command.GoodwillAmortisationYears.HasValue ? command.GoodwillAmortisationYears.Value : group.GoodwillAmortisationYears);
        group.SetUnrealisedProfitTax(
            command.DeferredTaxOnUnrealisedProfit.Value ?? group.DeferredTaxOnUnrealisedProfit,
            command.UnrealisedProfitTaxRate.HasValue ? command.UnrealisedProfitTaxRate.Value : group.UnrealisedProfitTaxRate);
        group.SetMappingRequired(command.RequireAccountMapping.Value ?? group.RequireAccountMapping);
        group.SetActive(command.IsActive.Value ?? group.IsActive);
        if (command.Notes.HasValue)
        {
            group.Annotate(command.Notes.Value);
        }

        if (command.SyntheticAccounts.Value is { } codes)
        {
            group.OverrideSyntheticAccounts(codes);
        }
    }

    private async Task<ConsolidationGroupDto> HandleCoreAsync(SaveConsolidationGroupCommand command, CancellationToken cancellationToken)
    {
        ConsolidationGroup group;
        if (command.Id is { } id)
        {
            group = await store.GetAsync(id, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            group = new ConsolidationGroup(command.Name.Value ?? string.Empty, command.GroupCurrency.Value ?? string.Empty);
            await groups.AddAsync(group, cancellationToken).ConfigureAwait(false);
        }

        Apply(group, command);
        if (command.Id is not null)
        {
            groups.Update(group);
        }

        return await store.PresentAsync(group, withRelations: false, cancellationToken).ConfigureAwait(false);
    }
}
