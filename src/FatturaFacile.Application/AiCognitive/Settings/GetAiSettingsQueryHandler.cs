// <copyright file="GetAiSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Handles <see cref="GetAiSettingsQuery"/> (Laravel "AiSettingsController::show").
/// </summary>
/// <param name="providers">The provider setups.</param>
/// <param name="policy">The automation policy.</param>
/// <param name="consent">The consent to external providers.</param>
/// <param name="presenter">The provider presenter.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAiSettingsQueryHandler(
    IRepository<AiProviderConfig> providers,
    AutomationPolicy policy,
    ITenantAiConsent consent,
    AiProviderPresenter presenter,
    IMapper mapper)
    : IRequestHandler<GetAiSettingsQuery, AiSettingsDto>
{
    /// <inheritdoc/>
    public Task<AiSettingsDto> Handle(GetAiSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AiSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var configs = await providers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var rules = new List<AutomationRuleSettingDto>();
        foreach (var workflow in SuggestionKinds.Workflows)
        {
            var rule = await policy.RuleAsync(workflow, cancellationToken).ConfigureAwait(false);
            rules.Add(mapper.Map<AutomationRuleSettingDto>(rule));
        }

        return new AiSettingsDto(
            await consent.AllowsExternalProvidersAsync(cancellationToken).ConfigureAwait(false),
            [.. configs.OrderBy(c => c.Provider, StringComparer.Ordinal).Select(presenter.Present)],
            rules,
            AiProviderDefaults.All,
            DataClassifications.All);
    }
}
