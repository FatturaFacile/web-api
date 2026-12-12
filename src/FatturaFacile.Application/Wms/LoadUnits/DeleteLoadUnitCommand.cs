// <copyright file="DeleteLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Deletes an empty load unit ("DELETE /api/v1/wms/load-units/{id}").
/// </summary>
/// <param name="LoadUnitId">The load unit.</param>
public sealed record DeleteLoadUnitCommand(Guid LoadUnitId) : ICommand<Unit>, ITransactionalRequest;
