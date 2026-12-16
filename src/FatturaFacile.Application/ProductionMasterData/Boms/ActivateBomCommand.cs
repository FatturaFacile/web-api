// <copyright file="ActivateBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Releases a draft revision.</summary>
/// <param name="Id">The revision.</param>
public sealed record ActivateBomCommand(Guid Id) : ICommand<BomDto>, ITransactionalRequest;
