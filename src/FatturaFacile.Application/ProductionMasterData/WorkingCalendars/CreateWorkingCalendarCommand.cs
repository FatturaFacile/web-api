// <copyright file="CreateWorkingCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Creates a working calendar.</summary>
public sealed record CreateWorkingCalendarCommand : WorkingCalendarFields, ICommand<WorkingCalendarDto>, ITransactionalRequest;
