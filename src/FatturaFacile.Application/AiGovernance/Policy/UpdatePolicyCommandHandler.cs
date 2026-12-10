// <copyright file="UpdatePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// Handles <see cref="UpdatePolicyCommand"/>.
/// </summary>
/// <param name="provider">The policy provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePolicyCommandHandler(AiPolicyProvider provider, IUnitOfWork unitOfWork) : IRequestHandler<UpdatePolicyCommand, PolicyDto>
{
    /// <inheritdoc/>
    public Task<PolicyDto> Handle(UpdatePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PolicyDto> HandleCoreAsync(UpdatePolicyCommand command, CancellationToken cancellationToken)
    {
        var policy = await provider.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        command.Fields.ApplyTo(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PolicyDto.From(policy);
    }
}
