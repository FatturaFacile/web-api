// <copyright file="DeletePackingParcelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Removes an open parcel and its content ("DELETE /api/v1/wms/packing/parcels/{id}").
/// </summary>
/// <param name="ParcelId">The parcel.</param>
public sealed record DeletePackingParcelCommand(Guid ParcelId) : ICommand<Unit>, ITransactionalRequest;
