// <copyright file="ApproveEngineeringChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Approves a submitted change.</summary>
/// <param name="Id">The change.</param>
public sealed record ApproveEngineeringChangeCommand(Guid Id) : ICommand<EngineeringChangeDto>, ITransactionalRequest;
