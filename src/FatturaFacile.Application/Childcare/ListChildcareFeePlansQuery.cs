// <copyright file="ListChildcareFeePlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the fee plans.</summary>
public sealed record ListChildcareFeePlansQuery : IRequest<IReadOnlyList<ChildcareFeePlanDto>>;
