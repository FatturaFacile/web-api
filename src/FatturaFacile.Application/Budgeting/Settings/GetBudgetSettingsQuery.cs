// <copyright file="GetBudgetSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Settings;

/// <summary>Reads the settings of the company.</summary>
public sealed record GetBudgetSettingsQuery : IQuery<BudgetSettingsDto>;
