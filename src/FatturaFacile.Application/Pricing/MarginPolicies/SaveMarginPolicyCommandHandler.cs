// <copyright file="SaveMarginPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Handles <see cref="SaveMarginPolicyCommand"/> (Laravel "PricingCrudController::store" and "update" on the margin policies).
/// </summary>
/// <param name="policies">The margin policies.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveMarginPolicyCommandHandler(
    IRepository<MarginPolicy> policies,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveMarginPolicyCommand, MarginPolicyDto>
{
    /// <inheritdoc/>
    public Task<MarginPolicyDto> Handle(SaveMarginPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(MarginPolicy policy, SaveMarginPolicyCommand command)
    {
        if (command.Scope.HasValue || command.ScopeId.HasValue)
        {
            policy.SetScope(command.Scope.Or(policy.Scope)!, command.ScopeId.Or(policy.ScopeId));
        }

        if (command.MinMarginPercent.HasValue)
        {
            policy.SetMinMargin(command.MinMarginPercent.Value!.Value);
        }

        if (command.CostBasis.HasValue || command.BlockOnViolation.HasValue || command.RequiresApprovalRole.HasValue)
        {
            policy.SetEnforcement(
                command.CostBasis.HasValue ? command.CostBasis.Value : policy.CostBasis,
                command.BlockOnViolation.Or(policy.BlockOnViolation) ?? policy.BlockOnViolation,
                command.RequiresApprovalRole.HasValue ? command.RequiresApprovalRole.Value : policy.RequiresApprovalRole);
        }
    }

    private async Task<MarginPolicyDto> HandleCoreAsync(SaveMarginPolicyCommand command, CancellationToken cancellationToken)
    {
        MarginPolicy policy;
        if (command.Id is { } id)
        {
            policy = await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.MarginPolicy();
            Apply(policy, command);
            policies.Update(policy);
        }
        else
        {
            policy = new MarginPolicy(command.Scope.Value!, command.MinMarginPercent.Value!.Value);
            policy.AssignTenant(tenants.TenantId);
            Apply(policy, command);
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MarginPolicyPresenter.Present(policy);
    }
}
