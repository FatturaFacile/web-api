// <copyright file="GetCustomsControlListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Gets the daily control list.</summary>
/// <param name="Date">The day, today when empty.</param>
public sealed record GetCustomsControlListQuery(DateOnly? Date) : IRequest<CustomsControlListDto>;
