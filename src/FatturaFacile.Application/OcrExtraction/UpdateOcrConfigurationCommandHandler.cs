// <copyright file="UpdateOcrConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="UpdateOcrConfigurationCommand"/>: the API keys are protected before they are stored and are never returned.</summary>
/// <param name="store">The configuration store.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOcrConfigurationCommandHandler(
    OcrConfigurationStore store,
    IRepository<OcrConfiguration> configurations,
    ISecretProtector secrets,
    OcrConfigurationPresenter presenter,
    OcrAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOcrConfigurationCommand, OcrConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OcrConfigurationDto> Handle(UpdateOcrConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrConfigurationDto> HandleCoreAsync(UpdateOcrConfigurationCommand request, CancellationToken cancellationToken)
    {
        var configuration = await store.GetOrAddAsync(cancellationToken).ConfigureAwait(false);
        configuration.PrimaryProvider = request.PrimaryProvider!;
        configuration.FallbackProvider = request.FallbackProvider;
        if (request.ProviderSettings is { } incoming)
        {
            configuration.ProviderSettingsJson = OcrProviderSettingsStore.Write(Merge(OcrProviderSettingsStore.Read(configuration.ProviderSettingsJson), incoming));
        }

        configuration.AutoConfirmConfidenceThreshold = request.AutoConfirmConfidenceThreshold ?? configuration.AutoConfirmConfidenceThreshold;
        configuration.AutoConfirmEnabled = request.AutoConfirmEnabled ?? configuration.AutoConfirmEnabled;
        configurations.Update(configuration);
        await audit.AppendConfigurationAsync(
            configuration,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["primary_provider"] = configuration.PrimaryProvider,
                ["fallback_provider"] = configuration.FallbackProvider,
                ["auto_confirm_enabled"] = configuration.AutoConfirmEnabled,
                ["auto_confirm_confidence_threshold"] = configuration.AutoConfirmConfidenceThreshold,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(configuration);
    }

    private Dictionary<string, OcrStoredProviderSettings> Merge(
        IReadOnlyDictionary<string, OcrStoredProviderSettings> stored,
        IReadOnlyDictionary<string, OcrProviderSettingsInput> incoming)
    {
        var merged = new Dictionary<string, OcrStoredProviderSettings>(StringComparer.Ordinal);
        foreach (var (name, input) in incoming)
        {
            merged[name] = new OcrStoredProviderSettings(input.Endpoint, input.Model, ProtectedKey(stored, name, input), input.Languages);
        }

        return merged;
    }

    private string? ProtectedKey(IReadOnlyDictionary<string, OcrStoredProviderSettings> stored, string name, OcrProviderSettingsInput input) =>
        input.ApiKey.HasValue ? Protect(input.ApiKey.Value) : stored.GetValueOrDefault(name)?.ProtectedApiKey;

    private string? Protect(string? key) => string.IsNullOrEmpty(key) ? null : secrets.Protect(key);
}
