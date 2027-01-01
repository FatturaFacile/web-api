// <copyright file="ScheduleRtiPickupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Puts a request on a route.</summary>
public sealed record ScheduleRtiPickupCommand(Guid Id, RtiScheduleInput Input) : ICommand<RtiPickupDto>, ITransactionalRequest;
