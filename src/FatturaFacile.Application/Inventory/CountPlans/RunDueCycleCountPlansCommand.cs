// <copyright file="RunDueCycleCountPlansCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Runs every active cycle count plan that is due today or earlier (or never ran).
/// </summary>
public sealed record RunDueCycleCountPlansCommand : ICommand<int>, ITransactionalRequest;
