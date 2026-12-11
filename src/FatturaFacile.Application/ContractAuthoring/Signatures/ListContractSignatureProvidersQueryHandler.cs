// <copyright file="ListContractSignatureProvidersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="ListContractSignatureProvidersQuery"/>.
/// </summary>
public sealed class ListContractSignatureProvidersQueryHandler : IRequestHandler<ListContractSignatureProvidersQuery, IReadOnlyList<string>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<string>> Handle(ListContractSignatureProvidersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(ContractSignatureProviders.Names);
    }
}
