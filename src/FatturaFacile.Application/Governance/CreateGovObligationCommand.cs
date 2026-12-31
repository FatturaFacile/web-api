// <copyright file="CreateGovObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Adds an obligation to the calendar.</summary>
/// <param name="Input">The obligation.</param>
public sealed record CreateGovObligationCommand(GovObligationInput Input) : ICommand<GovObligationDto>, ITransactionalRequest;
