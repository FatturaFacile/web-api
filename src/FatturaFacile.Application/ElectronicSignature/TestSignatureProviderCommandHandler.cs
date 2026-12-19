// <copyright file="TestSignatureProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="TestSignatureProviderCommand"/>. The built-in engine needs no connection and always passes; the other providers
/// have no adapter in this platform, so the check stops at the settings and never calls the remote service.
/// </summary>
/// <param name="configs">The provider configurations.</param>
/// <param name="vault">The credential vault.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
public sealed class TestSignatureProviderCommandHandler(IRepository<SignatureProviderConfig> configs, SignatureCredentialVault vault, SignatureProviderPresenter presenter, TimeProvider clock)
    : IRequestHandler<TestSignatureProviderCommand, SignatureProviderConfigDto>
{
    /// <summary>The outcome of a test that passed.</summary>
    public const string Ok = "ok";

    /// <summary>The outcome of a test that did not pass.</summary>
    public const string Failed = "failed";

    /// <inheritdoc/>
    public Task<SignatureProviderConfigDto> Handle(TestSignatureProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static (string Status, string Message) Evaluate(SignatureProviderConfig config, IReadOnlyDictionary<string, string> credentials)
    {
        if (SignatureProviderCatalog.IsAvailable(config.Provider))
        {
            return (Ok, "The built-in signature engine needs no connection.");
        }

        if (SignatureJson.ReadSettings(config.SettingsJson)?.BaseUrl is not { Length: > 0 })
        {
            return (Failed, "The base URL of the provider is not set.");
        }

        return SignatureCredentialVault.ConfiguredNames(credentials).Count == 0
            ? (Failed, "The credentials of the provider are missing.")
            : (Failed, "This platform has no adapter for the provider yet; no connection was attempted.");
    }

    private async Task<SignatureProviderConfigDto> HandleCoreAsync(TestSignatureProviderCommand request, CancellationToken cancellationToken)
    {
        var config = await configs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.ProviderConfigNotFound();
        var (status, message) = Evaluate(config, vault.Open(config.CredentialsProtected));
        config.LastTestedAt = clock.GetUtcNow().UtcDateTime;
        config.LastTestStatus = status;
        config.LastTestMessage = message;
        configs.Update(config);
        return presenter.Map(config);
    }
}
