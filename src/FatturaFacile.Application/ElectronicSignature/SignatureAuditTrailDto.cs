// <copyright file="SignatureAuditTrailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The audit trail of an envelope with the result of the check of its hash chain.</summary>
/// <param name="Entries">The entries in order.</param>
/// <param name="ChainValid">Whether the hash chain is intact.</param>
public sealed record SignatureAuditTrailDto(IReadOnlyList<SignatureAuditEntryDto> Entries, bool ChainValid);
