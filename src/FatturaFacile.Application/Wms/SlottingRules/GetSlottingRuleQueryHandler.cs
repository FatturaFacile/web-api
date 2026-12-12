// <copyright file="GetSlottingRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Handles <see cref="GetSlottingRuleQuery"/>.
/// </summary>
/// <param name="rules">The slotting rules.</param>
/// <param name="reader">The rule presenter.</param>
public sealed class GetSlottingRuleQueryHandler(IRepository<SlottingRule> rules, SlottingRuleReader reader)
    : IRequestHandler<GetSlottingRuleQuery, SlottingRuleDto>
{
    /// <inheritdoc/>
    public Task<SlottingRuleDto> Handle(GetSlottingRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlottingRuleDto> HandleCoreAsync(GetSlottingRuleQuery request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.SlottingRuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.SlottingRuleNotFound();
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
