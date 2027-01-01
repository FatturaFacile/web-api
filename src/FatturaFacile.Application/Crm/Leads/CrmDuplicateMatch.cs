// <copyright file="CrmDuplicateMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A record that looks like the same party.</summary>
/// <param name="RecordType">"lead", "contact" or "account".</param>
/// <param name="RecordId">The record.</param>
/// <param name="MatchType">What matched.</param>
/// <param name="Confidence">The confidence between 0 and 1.</param>
public sealed record CrmDuplicateMatch(string RecordType, Guid RecordId, string MatchType, decimal Confidence);
