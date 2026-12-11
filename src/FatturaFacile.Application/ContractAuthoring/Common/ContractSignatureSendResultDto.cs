// <copyright file="ContractSignatureSendResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// The outcome of sending a signature request (Laravel "SignatureRequestController::send"): the request and, for the built-in
/// provider, one signing token for each signer. The tokens are shown only here; the company stores their hash.
/// </summary>
/// <param name="Request">The request, now sent.</param>
/// <param name="SigningTokens">The personal signing token of each signer, by signer identifier.</param>
public sealed record ContractSignatureSendResultDto(
    ContractSignatureRequestDto Request,
    IReadOnlyDictionary<string, string> SigningTokens);
