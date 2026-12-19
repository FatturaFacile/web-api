// <copyright file="ReceiveSignatureWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Applies the callback a signature provider sends when something happens to an envelope it runs.</summary>
/// <param name="Provider">The provider named in the route.</param>
/// <param name="Body">The raw body of the callback; its HMAC-SHA256 is the credential.</param>
/// <param name="Signature">The hexadecimal HMAC-SHA256 of the body, with or without the "sha256=" prefix.</param>
/// <param name="Ip">The network address of the caller.</param>
/// <param name="UserAgent">The user agent of the caller.</param>
public sealed record ReceiveSignatureWebhookCommand(string? Provider, ReadOnlyMemory<byte> Body, string? Signature, string? Ip, string? UserAgent)
    : ICommand<SignatureWebhookResultDto>, ITransactionalRequest;
