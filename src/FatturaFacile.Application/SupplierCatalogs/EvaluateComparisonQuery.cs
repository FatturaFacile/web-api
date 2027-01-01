// <copyright file="EvaluateComparisonQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Compares the supplier offers for a list of materials.</summary>
/// <param name="Input">The input.</param>
public sealed record EvaluateComparisonQuery(EvaluateComparisonInput Input) : IRequest<ComparisonResultDto>;
