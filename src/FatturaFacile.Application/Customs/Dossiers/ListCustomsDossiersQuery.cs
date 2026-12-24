// <copyright file="ListCustomsDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Lists the dossiers of the company, newest first.</summary>
/// <param name="Status">Only this status.</param>
/// <param name="CustomerContactId">Only this customer.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsDossiersQuery(string? Status, Guid? CustomerContactId, GridRequest Grid) : IRequest<GridResult<CustomsDossierDto>>;
