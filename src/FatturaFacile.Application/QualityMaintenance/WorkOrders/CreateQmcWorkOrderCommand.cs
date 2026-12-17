// <copyright file="CreateQmcWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Opens a work order.</summary>
public sealed record CreateQmcWorkOrderCommand : QmcWorkOrderFields, ICommand<QmcWorkOrderDto>, ITransactionalRequest;
