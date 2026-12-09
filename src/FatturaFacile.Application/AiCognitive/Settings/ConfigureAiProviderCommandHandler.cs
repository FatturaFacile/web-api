// <copyright file="ConfigureAiProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Handles <see cref="ConfigureAiProviderCommand"/> (Laravel "ConfigureAiProviderHandler"): saves the provider setup of a tenant.
/// The API key is encrypted; the audit trail records that a key was set, never the key.
/// </summary>
/// <param name="providers">The provider setups.</param>
/// <param name="vault">The credential vault.</param>
/// <param name="auditor">The audit trail.</param>
/// <param name="presenter">The provider presenter.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfigureAiProviderCommandHandler(
    IRepository<AiProviderConfig> providers,
    AiCredentialVault vault,
    AiAuditor auditor,
    AiProviderPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfigureAiProviderCommand, AiProviderDto>
{
    /// <inheritdoc/>
    public Task<AiProviderDto> Handle(ConfigureAiProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AiProviderDto> HandleCoreAsync(ConfigureAiProviderCommand command, CancellationToken cancellationToken)
    {
        var config = (await providers.ListAsync(p => p.Provider == command.Provider, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = config is null;
        config ??= new AiProviderConfig(command.Provider);
        var stored = vault.Open(config.CredentialsEncrypted);
        var credentials = new Dictionary<string, string>(StringComparer.Ordinal);
        var extra = command.Extra.Or(fallback: null);
        foreach (var (key, value) in extra is { Count: > 0 } ? extra : AiCredentialVault.Extra(stored))
        {
            credentials[key] = value;
        }

        var apiKey = command.ApiKey.Or(fallback: null) ?? AiCredentialVault.ApiKey(stored);
        if (!string.IsNullOrEmpty(apiKey))
        {
            credentials[AiCredentialVault.ApiKeyField] = apiKey;
        }

        var isDefault = command.IsDefault.Or(fallback: false) == true;
        config.Label = command.Label.Or(fallback: null);
        config.IsEnabled = command.IsEnabled.Value == true;
        config.IsDefault = isDefault;
        config.Endpoint = command.Endpoint.Or(fallback: null);
        config.Model = command.Model.Or(fallback: null);
        config.LightModel = command.LightModel.Or(fallback: null);
        config.EmbeddingModel = command.EmbeddingModel.Or(fallback: null);
        config.CredentialsEncrypted = vault.Seal(credentials);
        config.MaxDataClassification = command.MaxDataClassification.Value!;
        config.PiiMaskingEnabled = command.PiiMaskingEnabled.Value == true;
        config.LatencySlaMs = command.LatencySlaMs.Or(fallback: null);
        config.MonthlyTokenBudget = command.MonthlyTokenBudget.Or(fallback: null) is { } budget ? (long)budget : null;
        config.RateLimitPerMinute = command.RateLimitPerMinute.Or(fallback: null);
        if (isNew)
        {
            await providers.AddAsync(config, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            providers.Update(config);
        }

        if (isDefault)
        {
            var id = config.Id;
            foreach (var other in await providers.ListAsync(p => p.Id != id && p.IsDefault, cancellationToken).ConfigureAwait(false))
            {
                other.IsDefault = false;
                providers.Update(other);
            }
        }

        var payload = new JsonObject
        {
            ["enabled"] = config.IsEnabled,
            ["default"] = config.IsDefault,
            ["pii_masking"] = config.PiiMaskingEnabled,
            ["max_data_classification"] = config.MaxDataClassification,
            ["has_api_key"] = apiKey is { Length: > 0 },
            ["monthly_token_budget"] = config.MonthlyTokenBudget,
        };
        _ = await auditor.RecordAsync(
            AiAuditEvents.ProviderConfigured,
            new AiAuditDetails(currentUser.UserId, "ai_provider_config", config.Id.ToString("D"), config.Provider, config.Model, Confidence: null, AiJson.Write(payload)),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(config);
    }
}
