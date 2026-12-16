// <copyright file="CreateManualItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Adds a manual forecast item.</summary>
public sealed record CreateManualItemCommand : ManualItemFields, ICommand<ManualItemDto>, ITransactionalRequest;
