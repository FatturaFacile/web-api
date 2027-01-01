// <copyright file="SaveRtiUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Creates or changes a serialized unit.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The input.</param>
public sealed record SaveRtiUnitCommand(Guid? Id, RtiUnitInput Input) : ICommand<RtiUnitDto>, ITransactionalRequest;
