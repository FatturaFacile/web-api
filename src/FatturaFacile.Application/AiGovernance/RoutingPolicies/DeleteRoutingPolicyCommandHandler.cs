// <copyright file="DeleteRoutingPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Handles <see cref="DeleteRoutingPolicyCommand"/>: the rule is deleted softly, so the baseline is not created again.
/// </summary>
/// <param name="catalogue">The routing rules.</param>
/// <param name="rules">The routing rules of the repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRoutingPolicyCommandHandler(RoutingPolicyCatalogue catalogue, IRepository<TenantLlmRoutingPolicy> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRoutingPolicyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRoutingPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
