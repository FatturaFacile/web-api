// <copyright file="DeleteRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Deletes a derivation rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
