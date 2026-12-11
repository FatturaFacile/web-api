// <copyright file="ContractTemplateClauseInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// A clause of the library to place in a contract template; the position is the order of the list.
/// </summary>
/// <param name="ClauseId">The clause of the library.</param>
/// <param name="IsOptional">Whether the clause is left out unless the caller asks for it.</param>
public sealed record ContractTemplateClauseInput(Guid? ClauseId, bool? IsOptional);
