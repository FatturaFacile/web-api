// <copyright file="SupplierRfqSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A request for quotation with the answers of the invited suppliers.</summary>
/// <param name="Id">The request.</param>
/// <param name="RfqNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="Status">The status.</param>
/// <param name="ResponseDeadline">The deadline.</param>
/// <param name="IsOpen">Whether bids are still accepted.</param>
/// <param name="Currency">The currency.</param>
/// <param name="InvitedCount">Invited suppliers.</param>
/// <param name="RespondedCount">Suppliers that answered.</param>
/// <param name="DeclinedCount">Suppliers that declined.</param>
public sealed record SupplierRfqSummaryDto(Guid Id, string RfqNumber, string Title, string Status, DateOnly ResponseDeadline, bool IsOpen, string Currency, int InvitedCount, int RespondedCount, int DeclinedCount);
