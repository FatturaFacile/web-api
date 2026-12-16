// <copyright file="CreateScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Creates a step-down schedule with its steps.</summary>
public sealed record CreateScheduleCommand : ScheduleFields, ICommand<ScheduleDto>, ITransactionalRequest;
