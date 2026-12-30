// <copyright file="ApplyNonProfitDefaultsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Handles <see cref="ApplyNonProfitDefaultsCommand"/>. What exists by code is left as it is.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="types">The membership types.</param>
/// <param name="plans">The fee plans.</param>
/// <param name="discounts">The family discounts.</param>
/// <param name="funds">The funds.</param>
/// <param name="translator">The translator of the names.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyNonProfitDefaultsCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMembershipType> types,
    IRepository<AssociationFeePlan> plans,
    IRepository<AssociationFamilyDiscount> discounts,
    IRepository<AssociationFundProject> funds,
    ITranslator translator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApplyNonProfitDefaultsCommand, NonProfitDefaultsDto>
{
    /// <inheritdoc/>
    public Task<NonProfitDefaultsDto> Handle(ApplyNonProfitDefaultsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> NameAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<NonProfitDefaultsDto> HandleCoreAsync(ApplyNonProfitDefaultsCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var createdTypes = 0;
        var createdPlans = 0;
        var createdFunds = 0;
        foreach (var (code, voting, feeFree) in NonProfitCategories.All)
        {
#pragma warning disable CA1308 // Translation keys are lower case.
            var key = $"associations.nonprofit.category_{code.ToLowerInvariant()}";
#pragma warning restore CA1308
            var name = await NameAsync(key, code, cancellationToken).ConfigureAwait(false);
            AssociationFeePlan? plan = null;
            if (!feeFree && request.Amounts is { } amounts && amounts.TryGetValue(code, out var amount) && amount > 0m)
            {
                var planCode = code + "_ANNUAL";
                var existing = await plans.ListAsync(p => p.Code == planCode, cancellationToken).ConfigureAwait(false);
                plan = existing.Count > 0 ? existing[0] : null;
                if (plan is null)
                {
                    var annual = await NameAsync("associations.nonprofit.annual_fee", "Annual fee", cancellationToken).ConfigureAwait(false);
                    plan = new AssociationFeePlan { Code = planCode, Name = $"{name} - {annual}", Amount = amount };
                    await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
                    createdPlans++;
                }
            }

            if (!await types.AnyAsync(t => t.Code == code, cancellationToken).ConfigureAwait(false))
            {
                await types.AddAsync(
                    new AssociationMembershipType { Code = code, Name = name, FeePlanId = plan?.Id, RequiresBoardDecision = true, HasVotingRights = voting },
                    cancellationToken).ConfigureAwait(false);
                createdTypes++;
            }
        }

        var discount = false;
        if (request.FamilyDiscountPercentage is { } percentage && !await discounts.AnyAsync(d => d.FromPosition == 2, cancellationToken).ConfigureAwait(false))
        {
            var label = await NameAsync("associations.nonprofit.family_discount", "Family discount", cancellationToken).ConfigureAwait(false);
            await discounts.AddAsync(new AssociationFamilyDiscount { Name = label, FromPosition = 2, Percentage = percentage }, cancellationToken).ConfigureAwait(false);
            discount = true;
        }

        if (request.FundTemplates)
        {
            foreach (var (code, fundType) in NonProfitCategories.Funds)
            {
                if (await funds.AnyAsync(f => f.Code == code, cancellationToken).ConfigureAwait(false))
                {
                    continue;
                }

#pragma warning disable CA1308 // Translation keys are lower case.
                var key = $"associations.nonprofit.fund_{code.ToLowerInvariant()}";
#pragma warning restore CA1308
                var name = await NameAsync(key, code, cancellationToken).ConfigureAwait(false);
                await funds.AddAsync(new AssociationFundProject { Code = code, Name = name, FundType = fundType }, cancellationToken).ConfigureAwait(false);
                createdFunds++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new NonProfitDefaultsDto(createdTypes, createdPlans, discount, createdFunds);
    }
}
