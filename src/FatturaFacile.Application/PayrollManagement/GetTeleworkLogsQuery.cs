// <copyright file="GetTeleworkLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the days a frontier worker logged in a year with the teleworking position they lead to.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record GetTeleworkLogsQuery(Guid EmployeeId, FrontierFilter Filter) : IQuery<FrontierTeleworkLogsDto>, IFrontierFiltered;
