// <copyright file="UpdateRoutingPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Handles <see cref="UpdateRoutingPolicyCommand"/>.
/// </summary>
/// <param name="catalogue">The routing rules.</param>
/// <param name="vault">The vault that protects the key.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRoutingPolicyCommandHandler(RoutingPolicyCatalogue catalogue, RoutingKeyVault vault, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRoutingPolicyCommand, RoutingPolicyDto>
{
    /// <inheritdoc/>
    public Task<RoutingPolicyDto> Handle(UpdateRoutingPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoutingPolicyDto> HandleCoreAsync(UpdateRoutingPolicyCommand command, CancellationToken cancellationToken)
    {
        var rule = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        command.ApplyTo(rule, isCreate: false, vault);
        RoutingPolicyGuard.Assert(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RoutingPolicyDto.From(rule);
    }
}
