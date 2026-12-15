// <copyright file="SeedScorecardDefaultsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Creates the default factors and rating bands; refused when the company already has either.</summary>
public sealed record SeedScorecardDefaultsCommand : ICommand<ScorecardDefaultsDto>, ITransactionalRequest;
