// <copyright file="ListDossierHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Lists the history of a dossier.</summary>
/// <param name="Id">The employee.</param>
public sealed record ListDossierHistoryQuery(Guid Id) : IRequest<IReadOnlyList<DossierHistoryDto>>;
