// <copyright file="StartRtiCycleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Starts a scheduled cycle.</summary>
public sealed record StartRtiCycleCommand(Guid Id) : ICommand<RtiCycleDto>, ITransactionalRequest;
