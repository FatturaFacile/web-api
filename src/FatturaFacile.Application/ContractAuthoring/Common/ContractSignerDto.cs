// <copyright file="ContractSignerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A signer of a signature request as the API returns it. The signing token is never part of it.
/// </summary>
/// <param name="Id">The signer.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Position">The position in the order.</param>
/// <param name="Status">The state: pending, signed or declined.</param>
/// <param name="SignedAt">When the signer signed.</param>
/// <param name="SignatureHash">The hash that proves the signature.</param>
/// <param name="DeclineReason">Why the signer declined.</param>
public sealed record ContractSignerDto(
    Guid Id,
    string Name,
    string Email,
    int Position,
    string Status,
    DateTime? SignedAt,
    string? SignatureHash,
    string? DeclineReason);
