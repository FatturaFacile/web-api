// <copyright file="ListCrmLeadWebhooksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Lists the web-to-lead addresses, newest first.</summary>
public sealed record ListCrmLeadWebhooksQuery : IQuery<IReadOnlyList<CrmLeadWebhookDto>>;
