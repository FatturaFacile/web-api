// <copyright file="CreateGovAuditPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Creates the draft plan of a year.</summary>
/// <param name="Input">The plan.</param>
public sealed record CreateGovAuditPlanCommand(GovAuditPlanInput Input) : ICommand<GovAuditPlanDto>, ITransactionalRequest;
