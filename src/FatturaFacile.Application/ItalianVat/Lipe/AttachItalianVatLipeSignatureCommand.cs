// <copyright file="AttachItalianVatLipeSignatureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Records the signature of the file made outside the ERP. Not transactional: a signature that does not verify is recorded
/// as invalid before the request is refused.
/// </summary>
public sealed record AttachItalianVatLipeSignatureCommand : ICommand<ItalianVatLipeDto>
{
    /// <summary>Gets the communication.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the detached signature, base64 encoded.</summary>
    public string? Signature { get; init; }

    /// <summary>Gets the signer certificate, PEM encoded.</summary>
    public string? Certificate { get; init; }
}
