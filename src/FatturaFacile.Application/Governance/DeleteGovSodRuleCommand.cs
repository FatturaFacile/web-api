// <copyright file="DeleteGovSodRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Deletes a segregation of duties rule; its violations are resolved by the next scan.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteGovSodRuleCommand(Guid Id)
    : ICommand<bool>, ITransactionalRequest;
