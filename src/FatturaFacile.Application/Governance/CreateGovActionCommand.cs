// <copyright file="CreateGovActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Raises a remediation action on a finding.</summary>
/// <param name="FindingId">The finding.</param>
/// <param name="Input">The fields.</param>
public sealed record CreateGovActionCommand(Guid FindingId, GovActionInput Input)
    : ICommand<GovActionDto>, ITransactionalRequest;
