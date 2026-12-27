// <copyright file="UpdateGovFindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes a finding that still needs work.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The fields sent.</param>
public sealed record UpdateGovFindingCommand(Guid Id, GovFindingInput Input)
    : ICommand<GovFindingDto>, ITransactionalRequest;
