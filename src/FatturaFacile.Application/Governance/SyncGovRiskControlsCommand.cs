// <copyright file="SyncGovRiskControlsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Replaces the controls of a risk.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The controls.</param>
public sealed record SyncGovRiskControlsCommand(Guid Id, GovRiskControlsInput Input) : ICommand<GovRiskDto>, ITransactionalRequest;
