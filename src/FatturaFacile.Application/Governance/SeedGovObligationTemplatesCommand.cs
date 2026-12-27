// <copyright file="SeedGovObligationTemplatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Creates the template obligations of the chosen frameworks that the company does not have yet.</summary>
/// <param name="Input">The choice.</param>
public sealed record SeedGovObligationTemplatesCommand(GovSeedObligationTemplatesInput Input) : ICommand<GovSeedObligationTemplatesResultDto>, ITransactionalRequest;
