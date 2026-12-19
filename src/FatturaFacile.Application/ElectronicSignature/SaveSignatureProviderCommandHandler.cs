// <copyright file="SaveSignatureProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="SaveSignatureProviderCommand"/>. The credentials are sealed with the secret protector, the PKCS#12 certificate
/// is opened with its password before it is stored, and only one configuration of the company is the default.
/// </summary>
/// <param name="configs">The provider configurations.</param>
/// <param name="vault">The credential vault.</param>
/// <param name="storage">The file storage.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSignatureProviderCommandHandler(IRepository<SignatureProviderConfig> configs, SignatureCredentialVault vault, SignatureStorage storage, SignatureProviderPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSignatureProviderCommand, SignatureProviderConfigDto>
{
    /// <inheritdoc/>
    public Task<SignatureProviderConfigDto> Handle(SaveSignatureProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureReadable(SignatureUpload certificate, string? password)
    {
        try
        {
            using var loaded = X509CertificateLoader.LoadPkcs12(certificate.Content.ToArray(), password);
            if (!loaded.HasPrivateKey)
            {
                throw SignatureErrors.CertificateUnreadable();
            }
        }
        catch (CryptographicException)
        {
            throw SignatureErrors.CertificateUnreadable();
        }
    }

    private static void Merge(Dictionary<string, string> stored, IReadOnlyDictionary<string, string?>? sent)
    {
        foreach (var (name, value) in sent ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            if (!string.IsNullOrEmpty(value) && !string.Equals(name, SignatureCredentialVault.CertificatePasswordField, StringComparison.Ordinal))
            {
                stored[name] = value;
            }
        }
    }

    private static string? SettingsOf(SaveSignatureProviderCommand request)
    {
        Dictionary<string, string> endpoints = [with(StringComparer.Ordinal)];
        foreach (var (name, value) in request.Endpoints ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            if (!string.IsNullOrEmpty(value))
            {
                endpoints[name] = value;
            }
        }

        var settings = new SignatureProviderSettingsDto { BaseUrl = request.BaseUrl, Endpoints = endpoints.Count == 0 ? null : endpoints };
        return request.BaseUrl is null && endpoints.Count == 0 ? null : SignatureJson.Write(settings);
    }

    private async Task<SignatureProviderConfigDto> HandleCoreAsync(SaveSignatureProviderCommand request, CancellationToken cancellationToken)
    {
        var isNew = request.Id is null;
        var config = isNew
            ? new SignatureProviderConfig()
            : await configs.GetByIdAsync(request.Id!.Value, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.ProviderConfigNotFound();
        if (request.IsDefault == true && request.IsActive != true)
        {
            throw SignatureErrors.DefaultProviderInactive();
        }

        config.Provider = string.IsNullOrEmpty(request.Provider) ? config.Provider : request.Provider;
        config.Jurisdiction = request.Jurisdiction!;
        config.Name = request.Name!.Trim();
        config.IsSandbox = request.IsSandbox!.Value;
        config.IsActive = request.IsActive!.Value;
        config.IsDefault = request.IsDefault!.Value;
        config.SettingsJson = SettingsOf(request);
        Dictionary<string, string> credentials = [with(StringComparer.Ordinal)];
        foreach (var (name, value) in vault.Open(config.CredentialsProtected))
        {
            credentials[name] = value;
        }

        Merge(credentials, request.Credentials);
        if (!string.IsNullOrEmpty(request.CertificatePassword))
        {
            credentials[SignatureCredentialVault.CertificatePasswordField] = request.CertificatePassword;
        }

        if (request.Certificate is { } certificate)
        {
            EnsureReadable(certificate, request.CertificatePassword);
            config.CertificatePath = storage.CertificatePathOf(config.Id);
            await storage.PutAsync(config.CertificatePath, certificate.Content, cancellationToken).ConfigureAwait(false);
        }

        config.CredentialsProtected = vault.Seal(credentials);
        if (isNew)
        {
            await configs.AddAsync(config, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            configs.Update(config);
        }

        if (config.IsDefault)
        {
            foreach (var other in await configs.ListAsync(c => c.IsDefault && c.Id != config.Id, cancellationToken).ConfigureAwait(false))
            {
                other.IsDefault = false;
                configs.Update(other);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Map(config);
    }
}
