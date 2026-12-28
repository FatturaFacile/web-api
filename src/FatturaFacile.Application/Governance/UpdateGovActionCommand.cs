// <copyright file="UpdateGovActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes a remediation action that is still to be carried out.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The fields sent.</param>
public sealed record UpdateGovActionCommand(Guid Id, GovActionInput Input)
    : ICommand<GovActionDto>, ITransactionalRequest;
