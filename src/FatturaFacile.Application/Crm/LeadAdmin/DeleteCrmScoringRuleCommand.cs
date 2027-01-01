// <copyright file="DeleteCrmScoringRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Deletes a scoring rule of either kind.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteCrmScoringRuleCommand(Guid Id) : ICommand<Unit>;
