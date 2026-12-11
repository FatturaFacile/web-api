// <copyright file="ContractTemplateClauseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A clause placed in a contract template, with the code and the title of the library clause.
/// </summary>
/// <param name="Id">The entry of the template.</param>
/// <param name="ClauseId">The clause of the library.</param>
/// <param name="Position">The position in the text, from 1.</param>
/// <param name="IsOptional">Whether the clause is left out unless the caller asks for it.</param>
/// <param name="Code">The code of the clause, or null when the clause is gone.</param>
/// <param name="Title">The title of the clause, or null when the clause is gone.</param>
public sealed record ContractTemplateClauseDto(Guid Id, Guid ClauseId, int Position, bool IsOptional, string? Code, string? Title);
