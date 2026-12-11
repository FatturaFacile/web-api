// <copyright file="GetPublicContractSigningQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// Handles <see cref="GetPublicContractSigningQuery"/>.
/// </summary>
/// <param name="viewer">The viewer of the signing page.</param>
public sealed class GetPublicContractSigningQueryHandler(ContractSigningViewer viewer) : IRequestHandler<GetPublicContractSigningQuery, PublicContractSigningDto>
{
    /// <inheritdoc/>
    public Task<PublicContractSigningDto> Handle(GetPublicContractSigningQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return viewer.ViewAsync(request.Token, cancellationToken);
    }
}
