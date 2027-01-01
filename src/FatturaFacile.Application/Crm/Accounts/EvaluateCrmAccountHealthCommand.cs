// <copyright file="EvaluateCrmAccountHealthCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Evaluates and stores the health of an account.</summary>
/// <param name="Id">The id.</param>
public sealed record EvaluateCrmAccountHealthCommand(Guid Id) : ICommand<CrmAccountHealthDto>, ITransactionalRequest;
