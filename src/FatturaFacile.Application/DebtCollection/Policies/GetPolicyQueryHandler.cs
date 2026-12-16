// <copyright file="GetPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Handles <see cref="GetPolicyQuery"/>.</summary>
/// <param name="reader">The policy reader.</param>
public sealed class GetPolicyQueryHandler(PolicyReader reader) : IRequestHandler<GetPolicyQuery, PolicyDto>
{
    /// <inheritdoc/>
    public Task<PolicyDto> Handle(GetPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PolicyDto> HandleCoreAsync(GetPolicyQuery request, CancellationToken cancellationToken) =>
        await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.PolicyNotFound();
}
