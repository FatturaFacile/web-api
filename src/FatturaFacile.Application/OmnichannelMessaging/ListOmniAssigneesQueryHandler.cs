// <copyright file="ListOmniAssigneesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListOmniAssigneesQuery"/>.</summary>
/// <param name="operators">The operators.</param>
public sealed class ListOmniAssigneesQueryHandler(OmniOperators operators) : IRequestHandler<ListOmniAssigneesQuery, IReadOnlyList<OmniOperatorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OmniOperatorDto>> Handle(ListOmniAssigneesQuery request, CancellationToken cancellationToken) =>
        operators.ListAsync(cancellationToken);
}
