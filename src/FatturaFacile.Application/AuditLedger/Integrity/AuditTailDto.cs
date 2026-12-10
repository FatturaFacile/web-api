// <copyright file="AuditTailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// The last entry of the audit chain.
/// </summary>
/// <param name="Sequence">The sequence.</param>
/// <param name="Hash">The hash.</param>
public sealed record AuditTailDto(long Sequence, string Hash);
