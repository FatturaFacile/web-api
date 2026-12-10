// <copyright file="CreateRoutingPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Handles <see cref="CreateRoutingPolicyCommand"/>.
/// </summary>
/// <param name="rules">The routing rules.</param>
/// <param name="vault">The vault that protects the key.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRoutingPolicyCommandHandler(IRepository<TenantLlmRoutingPolicy> rules, RoutingKeyVault vault, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRoutingPolicyCommand, RoutingPolicyDto>
{
    /// <inheritdoc/>
    public Task<RoutingPolicyDto> Handle(CreateRoutingPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoutingPolicyDto> HandleCoreAsync(CreateRoutingPolicyCommand command, CancellationToken cancellationToken)
    {
        var rule = new TenantLlmRoutingPolicy();
        command.ApplyTo(rule, isCreate: true, vault);
        RoutingPolicyGuard.Assert(rule);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RoutingPolicyDto.From(rule);
    }
}
