// <copyright file="DownloadSafetyDataSheetVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Reads the file of a safety data sheet revision (the legacy "SafetyDataSheetController::download").
/// </summary>
/// <param name="VersionId">The revision.</param>
public sealed record DownloadSafetyDataSheetVersionQuery(Guid VersionId) : IQuery<SafetySheetFile>;
