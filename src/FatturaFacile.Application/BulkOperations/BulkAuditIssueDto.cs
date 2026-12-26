// <copyright file="BulkAuditIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A data problem found by an audit.</summary>
/// <param name="RuleCode">The rule.</param>
/// <param name="Severity">The severity.</param>
/// <param name="AffectedCount">The number of records.</param>
/// <param name="SampleIds">Some of the records.</param>
public sealed record BulkAuditIssueDto(string RuleCode, string Severity, int AffectedCount, IReadOnlyList<Guid> SampleIds);
