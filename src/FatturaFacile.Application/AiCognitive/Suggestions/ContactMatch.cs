// <copyright file="ContactMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// The contact an extracted customer or supplier most likely is.
/// </summary>
/// <param name="Id">The contact.</param>
/// <param name="Confidence">How sure the match is, from 0 to 1.</param>
/// <param name="Reason">What matched: "email", "vat_number" or "company_name".</param>
public sealed record ContactMatch(Guid Id, decimal Confidence, string Reason);
