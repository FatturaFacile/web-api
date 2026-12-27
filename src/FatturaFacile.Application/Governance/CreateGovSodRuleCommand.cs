// <copyright file="CreateGovSodRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Adds a segregation of duties rule.</summary>
/// <param name="Input">The fields.</param>
public sealed record CreateGovSodRuleCommand(GovSodRuleInput Input)
    : ICommand<GovSodRuleDto>, ITransactionalRequest;
