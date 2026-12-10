// <copyright file="AuditMissingRangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// A range of sequences that is missing from the chain.
/// </summary>
/// <param name="From">The first missing sequence.</param>
/// <param name="To">The last missing sequence.</param>
public sealed record AuditMissingRangeDto(long From, long? To);
