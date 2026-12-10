// <copyright file="GetOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Options;

/// <summary>
/// Handles <see cref="GetOptionsQuery"/>.
/// </summary>
public sealed class GetOptionsQueryHandler : IRequestHandler<GetOptionsQuery, OptionsDto>
{
    /// <inheritdoc/>
    public Task<OptionsDto> Handle(GetOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new OptionsDto(
            DataSensitivityClasses.All,
            FeatureCodes.Features,
            FeatureCodes.BudgetValues,
            ActionCategories.All,
            RedactionModes.All,
            RegionCodes.All,
            PiiEntityTypes.All,
            [.. LlmProviders.All.Select(p => new ProviderOptionDto(p, LlmProviders.IsLocal(p), LlmProviders.DefaultRegion(p)))]));
    }
}
