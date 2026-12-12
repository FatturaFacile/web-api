// <copyright file="GetWaveRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Handles <see cref="GetWaveRuleQuery"/>.
/// </summary>
/// <param name="rules">The wave rules.</param>
/// <param name="reader">The rule presenter.</param>
public sealed class GetWaveRuleQueryHandler(IRepository<WaveRule> rules, WaveRuleReader reader)
    : IRequestHandler<GetWaveRuleQuery, WaveRuleDto>
{
    /// <inheritdoc/>
    public Task<WaveRuleDto> Handle(GetWaveRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WaveRuleDto> HandleCoreAsync(GetWaveRuleQuery request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.WaveRuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WaveRuleNotFound();
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
