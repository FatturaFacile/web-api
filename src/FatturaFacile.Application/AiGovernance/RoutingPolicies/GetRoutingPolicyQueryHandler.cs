// <copyright file="GetRoutingPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Handles <see cref="GetRoutingPolicyQuery"/>.
/// </summary>
/// <param name="catalogue">The routing rules.</param>
public sealed class GetRoutingPolicyQueryHandler(RoutingPolicyCatalogue catalogue) : IRequestHandler<GetRoutingPolicyQuery, RoutingPolicyDto>
{
    /// <inheritdoc/>
    public Task<RoutingPolicyDto> Handle(GetRoutingPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<RoutingPolicyDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        RoutingPolicyDto.From(await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false));
}
