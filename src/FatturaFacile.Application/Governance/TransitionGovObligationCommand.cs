// <copyright file="TransitionGovObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Starts, suspends, cancels or reactivates an obligation.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The change.</param>
public sealed record TransitionGovObligationCommand(Guid Id, GovTransitionInput Input) : ICommand<GovObligationDto>, ITransactionalRequest;
