// <copyright file="RotateCrmLeadWebhookSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Replaces the secret of a web-to-lead address.</summary>
/// <param name="Id">The address.</param>
public sealed record RotateCrmLeadWebhookSecretCommand(Guid Id) : ICommand<CrmLeadWebhookDto>;
