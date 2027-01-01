// <copyright file="ListQualificationCriteriaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists the checklist.</summary>
/// <param name="ActiveOnly">Only active criteria.</param>
public sealed record ListQualificationCriteriaQuery(bool ActiveOnly) : IRequest<IReadOnlyList<QualificationCriterionDto>>;
