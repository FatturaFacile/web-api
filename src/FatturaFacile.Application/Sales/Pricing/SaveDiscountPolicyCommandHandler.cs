// <copyright file="SaveDiscountPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Handles <see cref="SaveDiscountPolicyCommand"/> (Laravel "SalesPricingController::store" and "update" over
/// "DiscountPolicyService::save"): only a sales manager saves a policy, the header is written and, when rules are supplied,
/// they replace the stored ones.
/// </summary>
/// <param name="policies">The discount policy repository.</param>
/// <param name="rules">The rule repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveDiscountPolicyCommandHandler(
    IRepository<DiscountPolicy> policies,
    IRepository<DiscountPolicyRule> rules,
    SalesManagerGuard guard,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveDiscountPolicyCommand, DiscountPolicyDto>
{
    /// <inheritdoc/>
    public Task<DiscountPolicyDto> Handle(SaveDiscountPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(DiscountPolicy policy, SaveDiscountPolicyCommand command)
    {
        if (command.Code.HasValue || command.Name.HasValue)
        {
            policy.Rename(command.Code.HasValue ? command.Code.Value! : policy.Code, command.Name.HasValue ? command.Name.Value! : policy.Name);
        }

        if (command.DiscountType.HasValue || command.Value.HasValue)
        {
            policy.SetDiscount(command.DiscountType.Or(policy.DiscountType)!, command.Value.Or(policy.Value) ?? policy.Value);
        }

        if (command.MinOrderAmount.HasValue || command.MinQuantity.HasValue)
        {
            policy.SetThresholds(command.MinOrderAmount.Or(policy.MinOrderAmount) ?? 0m, command.MinQuantity.Or(policy.MinQuantity) ?? 0m);
        }

        if (command.ValidFrom.HasValue || command.ValidTo.HasValue)
        {
            policy.SetValidity(command.ValidFrom.Or(policy.ValidFrom), command.ValidTo.Or(policy.ValidTo));
        }

        if (command.IsActive.HasValue || command.Priority.HasValue || command.IsStackable.HasValue || command.AutoApply.HasValue)
        {
            policy.SetBehavior(
                command.IsActive.Or(policy.IsActive) ?? policy.IsActive,
                command.Priority.Or(policy.Priority) ?? policy.Priority,
                command.IsStackable.Or(policy.IsStackable) ?? policy.IsStackable,
                command.AutoApply.Or(policy.AutoApply) ?? policy.AutoApply);
        }

        if (command.ContactId.HasValue)
        {
            policy.LimitToContact(command.ContactId.Value);
        }
    }

    private async Task<DiscountPolicyDto> HandleCoreAsync(SaveDiscountPolicyCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        DiscountPolicy policy;
        IReadOnlyList<DiscountPolicyRule> current;
        if (command.Id is { } id)
        {
            policy = await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(DiscountPolicy), id);
            current = await rules.ListAsync(r => r.DiscountPolicyId == id, cancellationToken).ConfigureAwait(false);
            Apply(policy, command);
            policies.Update(policy);
        }
        else
        {
            policy = new DiscountPolicy(command.Code.Value!, command.Name.Value!);
            policy.AssignTenant(tenants.TenantId);
            current = [];
            Apply(policy, command);
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }

        if (command.Rules.Value is { } supplied)
        {
            foreach (var stale in current)
            {
                rules.Remove(stale);
            }

            current = await AddRulesAsync(policy, supplied, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DiscountPolicyProjection.Assemble(mapper, policy, current);
    }

    private async Task<IReadOnlyList<DiscountPolicyRule>> AddRulesAsync(DiscountPolicy policy, IReadOnlyList<DiscountPolicyRuleInput> inputs, CancellationToken cancellationToken)
    {
        var created = new List<DiscountPolicyRule>(inputs.Count);
        foreach (var input in inputs)
        {
            var rule = new DiscountPolicyRule(policy.Id);
            rule.AssignTenant(policy.TenantId);
            rule.SetTargets(input.ProductId, input.CustomerGroupId, input.ContactId);
            rule.SetDiscount(input.MinThreshold ?? 0m, input.DiscountPercent ?? 0m, input.DiscountFixedAmount ?? 0m);
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
            created.Add(rule);
        }

        return created;
    }
}
