// <copyright file="LockRosterPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Freezes a published roster as the baseline handed to payroll: nothing changes it afterwards.</summary>
/// <param name="PeriodId">The roster period.</param>
public sealed record LockRosterPeriodCommand(Guid PeriodId) : ICommand<RosterPeriodDto>, ITransactionalRequest;
