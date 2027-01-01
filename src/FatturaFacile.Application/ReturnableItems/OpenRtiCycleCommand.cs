// <copyright file="OpenRtiCycleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Opens a sanitation cycle.</summary>
/// <param name="Input">The input.</param>
public sealed record OpenRtiCycleCommand(RtiOpenCycleInput Input) : ICommand<RtiCycleDto>, ITransactionalRequest;
