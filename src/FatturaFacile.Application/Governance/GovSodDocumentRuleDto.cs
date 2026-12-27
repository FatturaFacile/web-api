// <copyright file="GovSodDocumentRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The segregation rule of one kind of document.</summary>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="Severity">The severity.</param>
/// <param name="IsActive">Whether the rule is checked.</param>
/// <param name="Configured">Whether the company has set the rule.</param>
public sealed record GovSodDocumentRuleDto(string DocumentType, string Severity, bool IsActive, bool Configured);
