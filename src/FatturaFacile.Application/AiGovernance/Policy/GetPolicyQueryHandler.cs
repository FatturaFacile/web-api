// <copyright file="GetPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// Handles <see cref="GetPolicyQuery"/>: the first read stores the defaults.
/// </summary>
/// <param name="provider">The policy provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPolicyQueryHandler(AiPolicyProvider provider, IUnitOfWork unitOfWork) : IRequestHandler<GetPolicyQuery, PolicyDto>
{
    /// <inheritdoc/>
    public Task<PolicyDto> Handle(GetPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PolicyDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var policy = await provider.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PolicyDto.From(policy);
    }
}
