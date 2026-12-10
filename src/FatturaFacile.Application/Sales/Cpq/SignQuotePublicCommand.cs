// <copyright file="SignQuotePublicCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The customer signs and accepts a quote from a signature link with a drawn or typed signature, optionally choosing the
/// optional lines and giving a purchase order number. Public: the token is the credential.
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerRole">The role of the signer.</param>
/// <param name="PurchaseOrderNumber">The purchase order number of the customer.</param>
/// <param name="SignatureType">The signature type, "drawn" or "typed".</param>
/// <param name="SignatureData">The base64 PNG of a drawn signature or the typed name.</param>
/// <param name="SelectedOptionalItemIds">The identifiers of the optional lines taken, or null to keep the selection.</param>
/// <param name="AcceptTerms">Whether the customer accepted the terms.</param>
/// <param name="IpAddress">The IP address of the customer.</param>
/// <param name="UserAgent">The user agent of the customer.</param>
public sealed record SignQuotePublicCommand(
    string? Token,
    string? SignerName,
    string? SignerRole,
    string? PurchaseOrderNumber,
    string? SignatureType,
    string? SignatureData,
    IReadOnlyList<string>? SelectedOptionalItemIds,
    bool? AcceptTerms,
    string? IpAddress,
    string? UserAgent) : ICommand<QuoteSignatureRequestDto>, ITransactionalRequest;
