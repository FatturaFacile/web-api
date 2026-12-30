// <copyright file="TransitionGovActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes the status of a remediation action.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The target status and notes.</param>
public sealed record TransitionGovActionCommand(Guid Id, GovTransitionInput Input)
    : ICommand<GovActionDto>, ITransactionalRequest;
