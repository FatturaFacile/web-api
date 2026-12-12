// <copyright file="DeletePackingStationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Removes a packing station ("DELETE /api/v1/wms/packing/stations/{id}"): a soft delete.
/// </summary>
/// <param name="PackingStationId">The station.</param>
public sealed record DeletePackingStationCommand(Guid PackingStationId) : ICommand<Unit>, ITransactionalRequest;
