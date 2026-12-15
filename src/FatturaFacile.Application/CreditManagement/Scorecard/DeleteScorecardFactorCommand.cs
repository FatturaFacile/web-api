// <copyright file="DeleteScorecardFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Deletes a scorecard factor; the scores already stored keep the weights they were computed with.</summary>
/// <param name="Id">The factor.</param>
public sealed record DeleteScorecardFactorCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
