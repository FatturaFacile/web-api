// <copyright file="ApproveMagicLinkQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Approves and signs a quote via a customer portal magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="SignerName">The signer name.</param>
/// <param name="SignatureData">Optional base64 signature data.</param>
/// <param name="Notes">Optional acceptance notes.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record ApproveMagicLinkQuoteCommand(
    string Token,
    string SignerName,
    string? SignatureData = null,
    string? Notes = null,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalQuoteDto>;
