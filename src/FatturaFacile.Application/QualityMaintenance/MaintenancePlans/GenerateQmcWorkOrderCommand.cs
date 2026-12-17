// <copyright file="GenerateQmcWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Opens the work order of a plan now.</summary>
/// <param name="Id">The plan.</param>
/// <param name="ScheduledDate">The wanted date.</param>
public sealed record GenerateQmcWorkOrderCommand(Guid Id, Optional<DateOnly?> ScheduledDate) : ICommand<QmcWorkOrderDto>, ITransactionalRequest;
