// <copyright file="ListPpeInspectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Gets the inspection history of an item, newest first.
/// </summary>
/// <param name="PpeId">The item.</param>
public sealed record ListPpeInspectionsQuery(Guid PpeId) : IRequest<IReadOnlyList<PpeInspectionDto>>;
