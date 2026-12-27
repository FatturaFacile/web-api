// <copyright file="UpdateGovRiskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes a risk that is not closed.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The changes.</param>
public sealed record UpdateGovRiskCommand(Guid Id, GovRiskInput Input) : ICommand<GovRiskDto>, ITransactionalRequest;
