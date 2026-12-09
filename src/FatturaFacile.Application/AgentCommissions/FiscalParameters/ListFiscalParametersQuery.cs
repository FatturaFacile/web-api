// <copyright file="ListFiscalParametersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Lists the statutory defaults and the overrides of the company.
/// </summary>
public sealed record ListFiscalParametersQuery : IRequest<IReadOnlyList<FiscalParameterDto>>;
