// <copyright file="ImportTeleworkAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Imports the days a worker clocked in, and the remote days of the human resources module, into the work location ledger of a year.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record ImportTeleworkAttendanceCommand(Guid EmployeeId, FrontierFilter Filter) : ICommand<FrontierImportResultDto>, ITransactionalRequest, IFrontierFiltered;
