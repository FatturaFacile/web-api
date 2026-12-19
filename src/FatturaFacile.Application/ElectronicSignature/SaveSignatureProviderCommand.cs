// <copyright file="SaveSignatureProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Creates a provider configuration or, with an identifier, changes one. The credentials that are not sent, or are blank, keep their
/// stored value, because the values are never returned; the settings and the flags are replaced.
/// </summary>
/// <param name="Id">The configuration to change, or <see langword="null"/> to create one.</param>
/// <param name="Provider">The provider; required to create, kept when it is not sent.</param>
/// <param name="Jurisdiction">The territory: CH, EU or BOTH.</param>
/// <param name="Name">The name.</param>
/// <param name="Credentials">The credentials by name.</param>
/// <param name="BaseUrl">The base address of the provider API (HTTPS).</param>
/// <param name="Endpoints">The paths of the endpoints by name.</param>
/// <param name="IsSandbox">Whether the configuration points to a test environment.</param>
/// <param name="IsActive">Whether the configuration can be used.</param>
/// <param name="IsDefault">Whether the configuration is the default; the others stop being it.</param>
/// <param name="Certificate">The PKCS#12 certificate, if one is uploaded.</param>
/// <param name="CertificatePassword">The password of the certificate.</param>
public sealed record SaveSignatureProviderCommand(
    Guid? Id,
    string? Provider,
    string? Jurisdiction,
    string? Name,
    IReadOnlyDictionary<string, string?>? Credentials,
    string? BaseUrl,
    IReadOnlyDictionary<string, string?>? Endpoints,
    bool? IsSandbox,
    bool? IsActive,
    bool? IsDefault,
    SignatureUpload? Certificate,
    string? CertificatePassword) : ICommand<SignatureProviderConfigDto>, ITransactionalRequest;
