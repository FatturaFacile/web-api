// <copyright file="ListCustomsDeclarationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Lists the declarations of the company, newest first, without their lines.</summary>
/// <param name="DeclarationType">Only this type.</param>
/// <param name="Status">Only this status.</param>
/// <param name="Mrn">Only this movement reference number.</param>
/// <param name="CustomsRegime">Only this customs system.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsDeclarationsQuery(string? DeclarationType, string? Status, string? Mrn, string? CustomsRegime, GridRequest Grid)
    : IRequest<GridResult<CustomsDeclarationDto>>;
