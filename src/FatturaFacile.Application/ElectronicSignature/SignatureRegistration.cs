// <copyright file="SignatureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Registers the services of the electronic signature module.</summary>
public static class SignatureRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddElectronicSignature(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<SignatureAuditTrail>();
        _ = services.AddScoped<SignatureStorage>();
        _ = services.AddScoped<SigningStore>();
        _ = services.AddScoped<SignatureMailer>();
        _ = services.AddScoped<SigningSecrets>();
        _ = services.AddScoped<SigningEngine>();
        _ = services.AddScoped<SigningGate>();
        _ = services.AddScoped<SignatureEnvelopeFinder>();
        _ = services.AddScoped<SignatureEnvelopeSender>();
        _ = services.AddScoped<SignatureRecipientFactory>();
        _ = services.AddScoped<SignableDocumentRegistry>();
        _ = services.AddScoped<SignaturePresenter>();
        _ = services.AddScoped<SignatureVerifier>();
        _ = services.AddScoped<SignatureCertificateWriter>();
        _ = services.AddScoped<SignatureBiometricVault>();
        _ = services.AddScoped<SignatureCredentialVault>();
        _ = services.AddScoped<SignatureProviderPresenter>();
        _ = services.AddScoped<SignaturePolicyResolver>();
        _ = services.AddScoped<SignatureProviderResolver>();
        _ = services.AddScoped<SignatureTrustLists>();
        return services;
    }
}
