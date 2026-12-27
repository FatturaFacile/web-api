// <copyright file="CreateGovFindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Raises a finding.</summary>
/// <param name="Input">The fields.</param>
public sealed record CreateGovFindingCommand(GovFindingInput Input)
    : ICommand<GovFindingDto>, ITransactionalRequest;
