// <copyright file="PayableBlockHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// One entry of the dispute and block history of an item.
/// </summary>
/// <param name="Id">The event.</param>
/// <param name="Kind">"dispute", "block" or "release".</param>
/// <param name="Reason">The audited reason.</param>
/// <param name="UserName">Who did it, when known.</param>
/// <param name="CreatedAt">When (ISO 8601).</param>
public sealed record PayableBlockHistoryDto(Guid Id, string Kind, string Reason, string? UserName, string CreatedAt);
