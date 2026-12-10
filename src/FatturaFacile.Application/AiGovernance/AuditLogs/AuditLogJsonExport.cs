// <copyright file="AuditLogJsonExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The JSON export of the register: the rows in chain order and the verification of the chain.
/// </summary>
/// <param name="Chain">The verification of the whole chain.</param>
/// <param name="Rows">The rows, one object per record keyed by column.</param>
public sealed record AuditLogJsonExport(AuditChainDto Chain, IReadOnlyList<IReadOnlyDictionary<string, string>> Rows);
