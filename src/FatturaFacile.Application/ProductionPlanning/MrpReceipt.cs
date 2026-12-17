// <copyright file="MrpReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>An expected receipt of an item on a day.</summary>
/// <param name="Date">The day.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Type">The kind of open document.</param>
/// <param name="ReferenceId">The open document or line.</param>
public sealed record MrpReceipt(DateOnly Date, decimal Quantity, string? Type = null, Guid? ReferenceId = null);
