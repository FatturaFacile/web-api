// <copyright file="GetTimesheetOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Reads the pickers.</summary>
public sealed record GetTimesheetOptionsQuery : IQuery<TimesheetOptionsDto>;
