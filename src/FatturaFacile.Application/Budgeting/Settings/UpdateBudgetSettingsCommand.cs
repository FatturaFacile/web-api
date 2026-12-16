// <copyright file="UpdateBudgetSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Settings;

/// <summary>Changes the settings of the company.</summary>
public sealed record UpdateBudgetSettingsCommand : ICommand<BudgetSettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the amber threshold.</summary>
    public Optional<decimal?> AmberThresholdPercent { get; init; }

    /// <summary>Gets the red threshold.</summary>
    public Optional<decimal?> RedThresholdPercent { get; init; }

    /// <summary>Gets the override validity.</summary>
    public Optional<int?> OverrideValidityDays { get; init; }
}
