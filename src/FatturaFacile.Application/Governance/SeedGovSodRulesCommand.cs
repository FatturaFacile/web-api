// <copyright file="SeedGovSodRulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Adopts the standard rules the company does not have yet.</summary>
public sealed record SeedGovSodRulesCommand
    : ICommand<GovSodSeedResultDto>, ITransactionalRequest;
