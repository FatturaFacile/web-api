// <copyright file="CampaignListIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A row left out of a recipient list.</summary>
/// <param name="Line">The line of the text where the row starts.</param>
/// <param name="Reason">"missing_email", "invalid_email", "too_many_values" or "value_too_long".</param>
/// <param name="Value">The address of the row.</param>
public sealed record CampaignListIssue(int Line, string Reason, string Value);
