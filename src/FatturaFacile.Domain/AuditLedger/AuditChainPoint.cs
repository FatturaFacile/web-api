// <copyright file="AuditChainPoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// A point of the audit chain that a checkpoint seals.
/// </summary>
/// <param name="Sequence">The sequence of the last entry the checkpoint covers.</param>
/// <param name="Hash">The hash of the chain at the sequence.</param>
/// <param name="Signature">The signature of the checkpoint.</param>
/// <param name="KeyVersion">The version of the key that signed it.</param>
public sealed record AuditChainPoint(long Sequence, string Hash, string Signature, int KeyVersion);
