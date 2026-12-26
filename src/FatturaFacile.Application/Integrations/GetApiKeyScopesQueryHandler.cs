// <copyright file="GetApiKeyScopesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Integrations;

/// <summary>Handles <see cref="GetApiKeyScopesQuery"/>.</summary>
/// <param name="options">The limits.</param>
public sealed class GetApiKeyScopesQueryHandler(IOptions<ApiKeyOptions> options) : IRequestHandler<GetApiKeyScopesQuery, ApiKeyScopesDto>
{
    /// <inheritdoc/>
    public Task<ApiKeyScopesDto> Handle(GetApiKeyScopesQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new ApiKeyScopesDto(ApiKeyScopes.All, options.Value.RateLimitPerMinute, options.Value.TenantRateLimitPerMinute));
}
