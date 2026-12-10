// <copyright file="AddContractClauseVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Adds a new wording to a clause; earlier versions stay unchanged and a retired clause takes no versions.
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="Body">The text.</param>
/// <param name="ChangeNote">What changed, or null.</param>
public sealed record AddContractClauseVersionCommand(Guid Id, string? Body, string? ChangeNote) : ICommand<ContractClauseDto>, ITransactionalRequest;
