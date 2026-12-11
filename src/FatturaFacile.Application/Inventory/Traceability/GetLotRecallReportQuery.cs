// <copyright file="GetLotRecallReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Reads the recall dossier of a lot without changing anything. Needs the "inventory.lots.recall" permission.
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record GetLotRecallReportQuery(Guid Id) : IQuery<LotRecallReportDto>;
