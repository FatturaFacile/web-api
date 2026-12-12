// <copyright file="DownloadLotCoaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Reads the certificate of analysis file of a lot (the legacy "StockLotController::downloadCoa").
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record DownloadLotCoaQuery(Guid Id) : IQuery<SafetySheetFile>;
