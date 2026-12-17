// <copyright file="DeleteWorkingCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Deletes a calendar no work center uses.</summary>
/// <param name="Id">The calendar.</param>
public sealed record DeleteWorkingCalendarCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
