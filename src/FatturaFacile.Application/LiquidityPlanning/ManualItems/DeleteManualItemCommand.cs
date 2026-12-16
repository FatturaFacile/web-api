// <copyright file="DeleteManualItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Removes a manual forecast item (soft delete).</summary>
/// <param name="Id">The item.</param>
public sealed record DeleteManualItemCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
