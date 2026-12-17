// <copyright file="ImplementEngineeringChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Releases an approved change as a new revision.</summary>
/// <param name="Id">The change.</param>
public sealed record ImplementEngineeringChangeCommand(Guid Id) : ICommand<EngineeringChangeDto>, ITransactionalRequest;
