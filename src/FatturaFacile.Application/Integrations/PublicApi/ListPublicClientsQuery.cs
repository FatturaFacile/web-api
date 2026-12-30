// <copyright file="ListPublicClientsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A page of customers ordered by name.</summary>
/// <param name="Search">Name, e-mail, VAT number or fiscal code, at least two characters.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size, at most 200.</param>
public sealed record ListPublicClientsQuery(string? Search, int? Page, int? PerPage) : IRequest<GridPagedResult<PublicClientDto>>;
