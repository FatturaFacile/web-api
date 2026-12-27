// <copyright file="UpdateGovObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes an open obligation.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The changes.</param>
public sealed record UpdateGovObligationCommand(Guid Id, GovObligationInput Input) : ICommand<GovObligationDto>, ITransactionalRequest;
