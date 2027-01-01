// <copyright file="ScheduleRtiPickupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Puts a request on a route.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The input.</param>
public sealed record ScheduleRtiPickupCommand(Guid Id, RtiScheduleInput Input) : ICommand<RtiPickupDto>, ITransactionalRequest;
