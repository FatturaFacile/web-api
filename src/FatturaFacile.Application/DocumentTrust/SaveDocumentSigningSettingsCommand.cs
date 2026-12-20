// <copyright file="SaveDocumentSigningSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Chooses how the company signs documents: with the local seal, or with its own certificate (cades).</summary>
/// <param name="Driver">The driver, local or cades.</param>
/// <param name="Certificate">The certificate, as PEM (cades only).</param>
/// <param name="PrivateKey">The private key, as PEM (cades only).</param>
/// <param name="Passphrase">The passphrase of the private key, when it is encrypted.</param>
public sealed record SaveDocumentSigningSettingsCommand(string? Driver, string? Certificate, string? PrivateKey, string? Passphrase)
    : ICommand<DocumentSigningSettingsDto>, ITransactionalRequest;
