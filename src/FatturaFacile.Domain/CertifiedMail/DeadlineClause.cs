// <copyright file="DeadlineClause.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A term found in an act: written in the text or the statutory term of the kind of act.
/// </summary>
/// <param name="Excerpt">The sentence.</param>
/// <param name="Value">The length, null for an immediate effect.</param>
/// <param name="Unit">Days or months.</param>
/// <param name="RuleCode">The provision or "explicit_clause".</param>
/// <param name="Jurisdiction">IT or CH.</param>
/// <param name="Immediate">Whether the effect is immediate.</param>
/// <param name="Explicit">Whether the text states the term.</param>
public sealed record DeadlineClause(string Excerpt, int? Value, string Unit, string RuleCode, string Jurisdiction, bool Immediate, bool Explicit);
