// <copyright file="DeleteDiscountPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Handles <see cref="DeleteDiscountPolicyCommand"/> (Laravel "DiscountPolicyService::delete"): the policy and its rules are
/// soft deleted; documents already saved keep the prices they got.
/// </summary>
/// <param name="policies">The discount policy repository.</param>
/// <param name="rules">The rule repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDiscountPolicyCommandHandler(
    IRepository<DiscountPolicy> policies,
    IRepository<DiscountPolicyRule> rules,
    SalesManagerGuard guard,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDiscountPolicyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDiscountPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var policy = await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DiscountPolicy), id);
        foreach (var rule in await rules.ListAsync(r => r.DiscountPolicyId == id, cancellationToken).ConfigureAwait(false))
        {
            rules.Remove(rule);
        }

        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
