// <copyright file="DeleteHolidayCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Deletes a holiday calendar.</summary>
/// <param name="Id">The calendar.</param>
public sealed record DeleteHolidayCalendarCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
