// <copyright file="OpenItemHoldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The dispute or the administrative block of an open item (the "hold" of the Laravel "OpenItemResource").
/// </summary>
/// <param name="Type">"dispute" or "administrative_block".</param>
/// <param name="Reason">The audited reason.</param>
/// <param name="HeldAt">When the item was put on hold (ISO 8601).</param>
/// <param name="HeldBy">The user who put the item on hold.</param>
public sealed record OpenItemHoldDto(string Type, string? Reason, string? HeldAt, Guid? HeldBy);
