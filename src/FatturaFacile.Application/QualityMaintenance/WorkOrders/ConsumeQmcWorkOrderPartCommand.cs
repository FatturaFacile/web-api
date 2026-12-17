// <copyright file="ConsumeQmcWorkOrderPartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Issues a spare part to a work order; the asset module validates and books it.</summary>
/// <param name="Issue">The issue of the asset module.</param>
public sealed record ConsumeQmcWorkOrderPartCommand(ConsumeWorkOrderPartCommand Issue) : ICommand<QmcWorkOrderDto>, ITransactionalRequest;
