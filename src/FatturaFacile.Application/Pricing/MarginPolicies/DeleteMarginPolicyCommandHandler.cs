// <copyright file="DeleteMarginPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Handles <see cref="DeleteMarginPolicyCommand"/>: the policy is soft-deleted.
/// </summary>
/// <param name="policies">The margin policies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMarginPolicyCommandHandler(IRepository<MarginPolicy> policies, IUnitOfWork unitOfWork) : IRequestHandler<DeleteMarginPolicyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteMarginPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteMarginPolicyCommand command, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.MarginPolicy();
        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
