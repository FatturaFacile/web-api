// <copyright file="GetCrmLeadSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Reads the lead settings.</summary>
public sealed record GetCrmLeadSettingsQuery : IQuery<CrmLeadSettingDto>;
