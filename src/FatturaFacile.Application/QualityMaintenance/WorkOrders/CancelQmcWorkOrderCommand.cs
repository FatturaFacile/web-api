// <copyright file="CancelQmcWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Cancels a work order without issued parts.</summary>
/// <param name="Cancellation">The cancellation of the asset module.</param>
public sealed record CancelQmcWorkOrderCommand(CancelWorkOrderCommand Cancellation) : ICommand<QmcWorkOrderDto>, ITransactionalRequest;
