// <copyright file="GetOaiConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiConfigurationQuery"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiConfigurationQueryHandler(OaiStore store, IMapper mapper) : IRequestHandler<GetOaiConfigurationQuery, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(GetOaiConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(GetOaiConfigurationQuery request, CancellationToken cancellationToken) =>
        mapper.Map<OaiConfigurationDto>(await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
