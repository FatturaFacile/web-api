// <copyright file="GenerateRtiUnitsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Creates a batch of numbered units.</summary>
/// <param name="Input">The input.</param>
public sealed record GenerateRtiUnitsCommand(RtiGenerateUnitsInput Input) : ICommand<IReadOnlyList<RtiUnitDto>>, ITransactionalRequest;
