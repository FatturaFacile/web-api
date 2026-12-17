// <copyright file="WaitQmcWorkOrderPartsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Puts a work order in progress on hold waiting for spare parts.</summary>
/// <param name="Id">The work order.</param>
public sealed record WaitQmcWorkOrderPartsCommand(Guid Id) : ICommand<QmcWorkOrderDto>, ITransactionalRequest;
