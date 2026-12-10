// <copyright file="GetTenantReportSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.TenantSettings;

/// <summary>
/// Gets the scheduled ERP report settings of the active company (the defaults when none were saved).
/// </summary>
public sealed record GetTenantReportSettingsQuery : IQuery<TenantReportSettingDto>;
