// <copyright file="AuditChainDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The result of recomputing the hash chain of the register of a tenant.
/// </summary>
/// <param name="Valid">True when every record chains to the previous one and carries the hash of its content.</param>
/// <param name="Checked">The records examined, up to and including the first broken one.</param>
/// <param name="BrokenAt">The sequence of the first broken record, or null when the chain is intact.</param>
public sealed record AuditChainDto(bool Valid, int Checked, int? BrokenAt);
