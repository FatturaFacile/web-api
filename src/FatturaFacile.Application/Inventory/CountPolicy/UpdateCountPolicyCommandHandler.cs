// <copyright file="UpdateCountPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPolicy;

/// <summary>
/// Handles <see cref="UpdateCountPolicyCommand"/>: the settings that are sent replace the stored ones, the others are kept. A tenant
/// that has no policy yet gets one made of the defaults and the sent settings.
/// </summary>
/// <param name="policies">The counting policies.</param>
/// <param name="access">The current user (the legacy gate "inventory.manage": owner or admin).</param>
/// <param name="tenants">The active tenant.</param>
public sealed class UpdateCountPolicyCommandHandler(IRepository<InventoryCountPolicy> policies, InventoryManagerAccess access, ITenantProvider tenants)
    : IRequestHandler<UpdateCountPolicyCommand, CountPolicyDto>
{
    /// <inheritdoc/>
    public Task<CountPolicyDto> Handle(UpdateCountPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Pick(Optional<string?> sent, string current) => sent.Value ?? current;

    private static T Pick<T>(Optional<T?> sent, T current)
        where T : struct => sent.Value ?? current;

    private static decimal? PickNullable(Optional<decimal?> sent, decimal? current) => sent.HasValue ? sent.Value : current;

    private async Task<CountPolicyDto> HandleCoreAsync(UpdateCountPolicyCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var stored = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var policy = stored ?? new InventoryCountPolicy();
        policy.SetAbc(
            Pick(request.AbcAShare, policy.AbcAShare),
            Pick(request.AbcBShare, policy.AbcBShare),
            Pick(request.AbcPeriodDays, policy.AbcPeriodDays),
            Pick(request.NewItemClass, policy.NewItemClass));
        policy.SetIntervals(
            Pick(request.IntervalDaysA, policy.IntervalDaysA),
            Pick(request.IntervalDaysB, policy.IntervalDaysB),
            Pick(request.IntervalDaysC, policy.IntervalDaysC));
        policy.SetRecount(
            Pick(request.BlindByDefault, policy.BlindByDefault),
            Pick(request.RevealFirstCountOnRecount, policy.RevealFirstCountOnRecount),
            PickNullable(request.RecountThresholdPercent, policy.RecountThresholdPercent),
            PickNullable(request.RecountThresholdValue, policy.RecountThresholdValue),
            Pick(request.MaxRecountRounds, policy.MaxRecountRounds));
        policy.SetApproval(
            Pick(request.ApprovalMode, policy.ApprovalMode),
            Pick(request.AutoApproveWithinTolerance, policy.AutoApproveWithinTolerance),
            PickNullable(request.Level1ThresholdPercent, policy.Level1ThresholdPercent),
            PickNullable(request.Level1ThresholdValue, policy.Level1ThresholdValue),
            PickNullable(request.Level2ThresholdPercent, policy.Level2ThresholdPercent),
            PickNullable(request.Level2ThresholdValue, policy.Level2ThresholdValue),
            Pick(request.EnforceSegregationOfDuties, policy.EnforceSegregationOfDuties));
        policy.SetAccounts(
            Pick(request.InventoryAccountCode, policy.InventoryAccountCode),
            Pick(request.GainAccountCode, policy.GainAccountCode),
            Pick(request.LossAccountCode, policy.LossAccountCode));

        if (stored is null)
        {
            policy.AssignTenant(tenants.TenantId);
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }

        return CountPolicyDto.From(policy);
    }

}
