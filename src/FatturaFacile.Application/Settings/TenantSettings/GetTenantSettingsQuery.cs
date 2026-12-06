// <copyright file="GetTenantSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// Gets the organization settings of the active tenant ("GET /api/v1/settings/tenant").
/// </summary>
public sealed record GetTenantSettingsQuery : IQuery<TenantSettingsDto>;
