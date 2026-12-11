// <copyright file="ContractSignatureRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// An e-signature request with its signers and, on the detail, its audit trail (Laravel "SignatureRequestResource").
/// </summary>
/// <param name="Id">The request.</param>
/// <param name="ContractKind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="DocumentVersionId">The text that is signed.</param>
/// <param name="Provider">The provider.</param>
/// <param name="ProviderReference">The reference the provider gave the request.</param>
/// <param name="Status">The state.</param>
/// <param name="OrderMode">The order of the signers: sequential or parallel.</param>
/// <param name="DocumentHash">The SHA-256 of the text that is signed.</param>
/// <param name="ExpiresOn">The day the request expires.</param>
/// <param name="SentAt">When the request was sent.</param>
/// <param name="CompletedAt">When every signer had signed.</param>
/// <param name="Signers">The signers in order.</param>
/// <param name="Events">The audit trail (the detail only), or null.</param>
/// <param name="CreatedAt">When the request was created.</param>
public sealed record ContractSignatureRequestDto(
    Guid Id,
    string ContractKind,
    Guid ContractId,
    Guid DocumentVersionId,
    string Provider,
    string? ProviderReference,
    string Status,
    string OrderMode,
    string DocumentHash,
    DateOnly? ExpiresOn,
    DateTime? SentAt,
    DateTime? CompletedAt,
    IReadOnlyList<ContractSignerDto> Signers,
    IReadOnlyList<ContractSignatureEventDto>? Events,
    DateTime? CreatedAt);
