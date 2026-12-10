// <copyright file="RevokeOptOutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Revokes an objection; the row stays as the evidence (Laravel "OptOutController@destroy").
/// </summary>
/// <param name="Id">The objection.</param>
public sealed record RevokeOptOutCommand(Guid Id) : ICommand<OptOutDto>, ITransactionalRequest;
