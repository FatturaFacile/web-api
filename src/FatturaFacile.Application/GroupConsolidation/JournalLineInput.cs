// <copyright file="JournalLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A line of a manual adjustment as sent by the client.</summary>
/// <param name="AccountCode">The group account.</param>
/// <param name="NodeId">The entity.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record JournalLineInput(string? AccountCode, Guid? NodeId, decimal? Debit, decimal? Credit);
