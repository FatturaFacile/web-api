// <copyright file="GetContractTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Shows a contract template with its ordered clauses.
/// </summary>
/// <param name="Id">The template.</param>
public sealed record GetContractTemplateQuery(Guid Id) : IQuery<ContractTemplateDto>;
