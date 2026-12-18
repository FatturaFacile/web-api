// <copyright file="DeleteOvertimeRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Deletes an overtime rule (soft delete).</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteOvertimeRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
