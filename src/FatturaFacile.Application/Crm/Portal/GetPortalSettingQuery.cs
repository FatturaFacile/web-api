// <copyright file="GetPortalSettingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// Gets the customer portal settings of the active tenant ("GET /api/v1/crm/portal-settings").
/// </summary>
public sealed record GetPortalSettingQuery : IQuery<PortalSettingDto>;
