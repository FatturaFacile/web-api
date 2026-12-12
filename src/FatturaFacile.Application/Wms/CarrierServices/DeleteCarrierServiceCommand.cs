// <copyright file="DeleteCarrierServiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Removes a carrier service ("DELETE /api/v1/wms/carrier-services/{id}"): a soft delete.
/// </summary>
/// <param name="CarrierServiceId">The service.</param>
public sealed record DeleteCarrierServiceCommand(Guid CarrierServiceId) : ICommand<Unit>, ITransactionalRequest;
