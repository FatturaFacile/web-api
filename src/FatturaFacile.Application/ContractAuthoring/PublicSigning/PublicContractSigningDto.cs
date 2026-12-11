// <copyright file="PublicContractSigningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// What the holder of a signing link sees (Laravel "PublicSigningService::view"): the text to sign, who signs and whether it is the
/// turn of the holder.
/// </summary>
/// <param name="Status">The state of the request; a sent request past its expiry day shows as expired.</param>
/// <param name="SignerStatus">The state of the holder of the link.</param>
/// <param name="SignerName">The name of the holder of the link.</param>
/// <param name="CanSign">Whether the holder can sign now.</param>
/// <param name="WaitingForPrevious">Whether a signer who comes first has not signed yet.</param>
/// <param name="ExpiresOn">The day the request expires.</param>
/// <param name="DocumentHash">The SHA-256 of the text that is signed.</param>
/// <param name="Body">The text to sign.</param>
/// <param name="CompanyName">The name of the company that asks for the signature.</param>
/// <param name="Signers">The signers in order.</param>
public sealed record PublicContractSigningDto(
    string Status,
    string SignerStatus,
    string SignerName,
    bool CanSign,
    bool WaitingForPrevious,
    DateOnly? ExpiresOn,
    string DocumentHash,
    string Body,
    string? CompanyName,
    IReadOnlyList<PublicContractSignerDto> Signers);
