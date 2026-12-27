// <copyright file="TransitionGovFindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes the status of a finding.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The target status and notes.</param>
public sealed record TransitionGovFindingCommand(Guid Id, GovTransitionInput Input)
    : ICommand<GovFindingDto>, ITransactionalRequest;
