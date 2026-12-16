// <copyright file="GetSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LiquidityPlanning.Common;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Settings;

/// <summary>Handles <see cref="GetSettingsQuery"/>.</summary>
/// <param name="reader">The settings reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSettingsQueryHandler(LiquiditySettingsReader reader, IMapper mapper)
    : IRequestHandler<GetSettingsQuery, LiquiditySettingsDto>
{
    /// <inheritdoc/>
    public Task<LiquiditySettingsDto> Handle(GetSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<LiquiditySettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var settings = await reader.CurrentAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LiquiditySettingsDto>(settings);
    }
}
