// <copyright file="ListSafetyDataSheetVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Lists the revisions of a safety data sheet, the latest first (the legacy "SafetyDataSheetController::versions").
/// </summary>
/// <param name="Id">The sheet.</param>
public sealed record ListSafetyDataSheetVersionsQuery(Guid Id) : IQuery<IReadOnlyList<SafetyDataSheetVersionDto>>;
