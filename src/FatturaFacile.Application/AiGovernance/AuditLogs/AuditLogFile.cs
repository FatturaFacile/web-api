// <copyright file="AuditLogFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The CSV file of an export of the register.
/// </summary>
/// <param name="FileName">The name of the file, "ai-audit-register-{yyyyMMdd-HHmmss}.csv".</param>
/// <param name="Content">The UTF-8 bytes.</param>
public sealed record AuditLogFile(string FileName, ReadOnlyMemory<byte> Content);
