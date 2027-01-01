// <copyright file="PortalQuoteInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A simple quote, sent once.</summary>
/// <param name="QuoteReference">The reference.</param>
/// <param name="ValidUntil">The validity.</param>
/// <param name="LeadTimeDays">The lead time of the lines without their own.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record PortalQuoteInput(string? QuoteReference, DateOnly? ValidUntil, int? LeadTimeDays, string? Notes, IReadOnlyList<PortalQuoteLineInput>? Lines);
