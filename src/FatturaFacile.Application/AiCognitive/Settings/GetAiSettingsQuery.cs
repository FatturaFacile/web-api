// <copyright file="GetAiSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Reads the AI governance settings of the tenant.
/// </summary>
public sealed record GetAiSettingsQuery : IQuery<AiSettingsDto>;
