// <copyright file="GetConstructionHoursQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads the hours balance of an employee over an accounting year of a construction agreement.</summary>
/// <param name="Fields">The query string.</param>
public sealed record GetConstructionHoursQuery(ConstructionReportFields Fields) : IQuery<ConstructionHoursDto>, IConstructionReportRequest;
