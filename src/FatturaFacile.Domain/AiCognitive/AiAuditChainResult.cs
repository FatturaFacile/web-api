// <copyright file="AiAuditChainResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The outcome of the verification of the audit hash chain of a tenant.
/// </summary>
/// <param name="Valid">True when every entry follows the previous one and carries its own hash.</param>
/// <param name="Checked">How many entries were verified before the first break.</param>
/// <param name="BrokenAt">The sequence of the first entry that breaks the chain, or <see langword="null"/>.</param>
public sealed record AiAuditChainResult(bool Valid, int Checked, long? BrokenAt);
