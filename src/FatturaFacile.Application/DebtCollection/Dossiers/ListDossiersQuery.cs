// <copyright file="ListDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Lists the enforcement dossiers, newest first.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
/// <param name="CustomerId">The customer to keep, as query-string text.</param>
public sealed record ListDossiersQuery(GridRequest Grid, Optional<string?> CustomerId) : IQuery<GridResult<DossierDto>>;
