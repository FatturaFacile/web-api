// <copyright file="GetSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Settings;

/// <summary>Reads the settings of the tenant, the defaults of its country when nothing was saved.</summary>
public sealed record GetSettingsQuery : IQuery<LiquiditySettingsDto>;
