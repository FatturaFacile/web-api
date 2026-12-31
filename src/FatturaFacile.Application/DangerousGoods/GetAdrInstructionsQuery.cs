// <copyright file="GetAdrInstructionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Prints the written instructions of a delivery note.</summary>
/// <param name="DeliveryNoteId">The DeliveryNoteId.</param>
/// <param name="Language">The Language.</param>
public sealed record GetAdrInstructionsQuery(Guid DeliveryNoteId, string? Language) : IQuery<SafetySheetFile>;
