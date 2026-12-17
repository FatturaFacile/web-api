// <copyright file="DeleteMpsScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Schedules;

/// <summary>Removes an item from a horizon.</summary>
/// <param name="Id">The item schedule.</param>
public sealed record DeleteMpsScheduleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
