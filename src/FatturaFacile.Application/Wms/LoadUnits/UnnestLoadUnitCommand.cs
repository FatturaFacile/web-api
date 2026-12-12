// <copyright file="UnnestLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Takes a unit out of its carrier ("POST /api/v1/wms/load-units/{id}/unnest").
/// </summary>
/// <param name="LoadUnitId">The unit.</param>
public sealed record UnnestLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest;
