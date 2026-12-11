// <copyright file="ListSafetyDataSheetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Lists the safety data sheets by title with their current revision (the legacy "SafetyDataSheetController::index").
/// </summary>
/// <param name="ProductId">The product to keep.</param>
/// <param name="ProductFilterRequested">Whether a product filter was sent.</param>
public sealed record ListSafetyDataSheetsQuery(Guid? ProductId, bool ProductFilterRequested) : IQuery<IReadOnlyList<SafetyDataSheetDto>>;
