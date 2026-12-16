// <copyright file="ListPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Handles <see cref="ListPoliciesQuery"/>.</summary>
/// <param name="defaults">The provisioner of the standard policies.</param>
/// <param name="reader">The policy reader.</param>
public sealed class ListPoliciesQueryHandler(DefaultPolicyProvisioner defaults, PolicyReader reader)
    : IRequestHandler<ListPoliciesQuery, IReadOnlyList<PolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PolicyDto>> Handle(ListPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PolicyDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await defaults.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ListAsync(cancellationToken).ConfigureAwait(false);
    }
}
