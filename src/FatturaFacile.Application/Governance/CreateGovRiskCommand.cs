// <copyright file="CreateGovRiskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Registers a risk.</summary>
/// <param name="Input">The risk.</param>
public sealed record CreateGovRiskCommand(GovRiskInput Input) : ICommand<GovRiskDto>, ITransactionalRequest;
