// <copyright file="EvaluateDunningReadinessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Raises the dunning level of the overdue collections and returns those that rose.</summary>
public sealed record EvaluateDunningReadinessCommand : ICommand<DunningReadinessDto>, ITransactionalRequest;
