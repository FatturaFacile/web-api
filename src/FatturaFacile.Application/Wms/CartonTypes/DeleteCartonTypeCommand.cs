// <copyright file="DeleteCartonTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Removes a carton type ("DELETE /api/v1/wms/packing/carton-types/{id}"): a soft delete.
/// </summary>
/// <param name="CartonTypeId">The carton type.</param>
public sealed record DeleteCartonTypeCommand(Guid CartonTypeId) : ICommand<Unit>, ITransactionalRequest;
