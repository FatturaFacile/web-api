// <copyright file="GetHealthExpenseSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Reads the Tessera Sanitaria settings of the tenant.</summary>
public sealed record GetHealthExpenseSettingsQuery : IRequest<HealthExpenseSettingDto>;
