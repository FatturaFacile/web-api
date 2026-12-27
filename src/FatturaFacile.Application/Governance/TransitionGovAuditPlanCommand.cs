// <copyright file="TransitionGovAuditPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Approves or closes a plan.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The change.</param>
public sealed record TransitionGovAuditPlanCommand(Guid Id, GovTransitionInput Input) : ICommand<GovAuditPlanDto>, ITransactionalRequest;
