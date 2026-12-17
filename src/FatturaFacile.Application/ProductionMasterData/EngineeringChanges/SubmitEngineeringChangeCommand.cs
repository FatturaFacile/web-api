// <copyright file="SubmitEngineeringChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Submits a draft change for approval.</summary>
/// <param name="Id">The change.</param>
public sealed record SubmitEngineeringChangeCommand(Guid Id) : ICommand<EngineeringChangeDto>, ITransactionalRequest;
