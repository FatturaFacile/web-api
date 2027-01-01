// <copyright file="DeleteCrmRoutingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Deletes a routing rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteCrmRoutingRuleCommand(Guid Id) : ICommand<Unit>;
