// <copyright file="CreateContractClauseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Creates a clause with its first wording: version 1, state draft.
/// </summary>
/// <param name="Code">The code, unique in the company.</param>
/// <param name="Title">The title.</param>
/// <param name="Category">The category, or null.</param>
/// <param name="Body">The text of the first version.</param>
/// <param name="ChangeNote">The note of the first version, or null.</param>
public sealed record CreateContractClauseCommand(string? Code, string? Title, string? Category, string? Body, string? ChangeNote)
    : ICommand<ContractClauseDto>, ITransactionalRequest;
