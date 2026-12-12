// <copyright file="GetRmaAuthorizationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Handles <see cref="GetRmaAuthorizationQuery"/> (Laravel "RmaController@show").
/// </summary>
/// <param name="reader">The return reader.</param>
public sealed class GetRmaAuthorizationQueryHandler(RmaAuthorizationReader reader) : IRequestHandler<GetRmaAuthorizationQuery, RmaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(GetRmaAuthorizationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaAuthorizationDto> HandleCoreAsync(GetRmaAuthorizationQuery request, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
