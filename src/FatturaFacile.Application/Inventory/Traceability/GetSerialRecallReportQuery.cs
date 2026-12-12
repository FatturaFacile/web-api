// <copyright file="GetSerialRecallReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Gets the recall dossier of a serial number (the legacy "StockSerialController::recallReport"); it needs the permission
/// "inventory.lots.recall".
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record GetSerialRecallReportQuery(Guid Id) : IQuery<SerialRecallReportDto>;
