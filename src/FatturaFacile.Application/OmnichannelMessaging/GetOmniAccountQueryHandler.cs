// <copyright file="GetOmniAccountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniAccountQuery"/>.</summary>
/// <param name="rules">The account rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOmniAccountQueryHandler(OmniAccounts rules, IMapper mapper)
    : IRequestHandler<GetOmniAccountQuery, OmniAccountDto>
{
    /// <inheritdoc/>
    public Task<OmniAccountDto> Handle(GetOmniAccountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniAccountDto> HandleCoreAsync(GetOmniAccountQuery request, CancellationToken cancellationToken) =>
        mapper.Map<OmniAccountDto>(await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
