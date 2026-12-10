// <copyright file="TransitionContractClauseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Moves a clause to draft, approved or retired. A clause without a version cannot be approved; a retired one is final.
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="Status">The new state.</param>
public sealed record TransitionContractClauseCommand(Guid Id, string? Status) : ICommand<ContractClauseDto>, ITransactionalRequest;
