// <copyright file="SignatureProviderCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// What every signature provider can issue and where. The built-in engine is the only one with an adapter in this platform: the other
/// providers can be configured and listed, but they are marked as not available and an envelope cannot use them.
/// </summary>
public static class SignatureProviderCatalog
{
    private static readonly string[] BuiltInChecks = [SignatureAuthMethods.EmailLink, SignatureAuthMethods.SmsOtp, SignatureAuthMethods.GraphometricTablet];

    /// <summary>Gets the capabilities of every provider.</summary>
    public static IReadOnlyList<SignatureProviderCapabilityDto> All { get; } =
    [
        new(SignatureProviders.Native, [SignatureLevels.Fes, SignatureLevels.Fea], SignatureProviderJurisdictions.All, BuiltInChecks, Available: true),
        new(SignatureProviders.Swisscom, [SignatureLevels.Fea, SignatureLevels.Feq], [SignatureProviderJurisdictions.Ch, SignatureProviderJurisdictions.Both], [SignatureAuthMethods.MobileApp, SignatureAuthMethods.SwissId], Available: false),
        new(SignatureProviders.InfoCert, [SignatureLevels.Fea, SignatureLevels.Feq], [SignatureProviderJurisdictions.Eu, SignatureProviderJurisdictions.Both], [SignatureAuthMethods.SmsOtp, SignatureAuthMethods.VideoId, SignatureAuthMethods.SpidCie], Available: false),
        new(SignatureProviders.Namirial, SignatureLevels.All, [SignatureProviderJurisdictions.Eu, SignatureProviderJurisdictions.Both], [SignatureAuthMethods.SmsOtp, SignatureAuthMethods.VideoId, SignatureAuthMethods.SpidCie], Available: false),
        new(SignatureProviders.Skribble, SignatureLevels.All, SignatureProviderJurisdictions.All, [SignatureAuthMethods.SmsOtp, SignatureAuthMethods.VideoId, SignatureAuthMethods.SwissId], Available: false),
        new(SignatureProviders.DeepSign, [SignatureLevels.Fea, SignatureLevels.Feq], [SignatureProviderJurisdictions.Ch, SignatureProviderJurisdictions.Both], [SignatureAuthMethods.SwissId, SignatureAuthMethods.MobileApp], Available: false),
        new(SignatureProviders.Aruba, [SignatureLevels.Fea, SignatureLevels.Feq], [SignatureProviderJurisdictions.Eu, SignatureProviderJurisdictions.Both], [SignatureAuthMethods.SmsOtp, SignatureAuthMethods.SpidCie], Available: false),
    ];

    /// <summary>Tells whether this platform has an adapter that runs a provider.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>True for the built-in engine.</returns>
    public static bool IsAvailable(string provider) => SignatureProviders.Operational.Contains(provider, StringComparer.Ordinal);
}
