// <copyright file="GetProcurementSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Reads the procurement settings of the tenant ("GET /procurement/settings"); the default row is created on first use.
/// </summary>
public sealed record GetProcurementSettingsQuery : IQuery<ProcurementSettingsDto>;
