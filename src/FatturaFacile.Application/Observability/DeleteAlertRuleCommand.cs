// <copyright file="DeleteAlertRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Deletes a rule and resolves its incidents.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteAlertRuleCommand(Guid Id) : IRequest;
