// <copyright file="TransitionGovAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes the status of an internal audit.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The target status and notes.</param>
public sealed record TransitionGovAuditCommand(Guid Id, GovTransitionInput Input)
    : ICommand<GovAuditDto>, ITransactionalRequest;
