// <copyright file="ListCommunicationAssigneesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OmnichannelMessaging;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListCommunicationAssigneesQuery"/>.</summary>
/// <param name="operators">The members of the company.</param>
public sealed class ListCommunicationAssigneesQueryHandler(OmniOperators operators) : IRequestHandler<ListCommunicationAssigneesQuery, IReadOnlyList<OmniOperatorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OmniOperatorDto>> Handle(ListCommunicationAssigneesQuery request, CancellationToken cancellationToken)
        => operators.ListAsync(cancellationToken);
}
