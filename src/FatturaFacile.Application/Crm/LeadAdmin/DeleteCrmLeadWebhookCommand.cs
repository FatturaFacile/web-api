// <copyright file="DeleteCrmLeadWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Deletes a web-to-lead address.</summary>
/// <param name="Id">The address.</param>
public sealed record DeleteCrmLeadWebhookCommand(Guid Id) : ICommand<Unit>;
