// <copyright file="TransitionGovRiskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes the status of a risk.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The change.</param>
public sealed record TransitionGovRiskCommand(Guid Id, GovTransitionInput Input) : ICommand<GovRiskDto>, ITransactionalRequest;
