// <copyright file="UpdateGovSodRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes a segregation of duties rule; the code cannot change.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The fields.</param>
public sealed record UpdateGovSodRuleCommand(Guid Id, GovSodRuleInput Input)
    : ICommand<GovSodRuleDto>, ITransactionalRequest;
