// <copyright file="OwnRfqDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A request with its lines and the own bid.</summary>
/// <param name="Id">The request.</param>
/// <param name="RfqNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ResponseDeadline">The deadline.</param>
/// <param name="InvitationStatus">The state of the invitation.</param>
/// <param name="CanQuote">Whether a bid can still be sent.</param>
/// <param name="Notes">The notes of the buyer.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Quote">The own bid.</param>
public sealed record OwnRfqDetailDto(Guid Id, string RfqNumber, string Title, string Status, string Currency, DateOnly ResponseDeadline, string? InvitationStatus, bool CanQuote, string? Notes, IReadOnlyList<OwnRfqLineDto> Lines, OwnRfqQuoteDto? Quote);
