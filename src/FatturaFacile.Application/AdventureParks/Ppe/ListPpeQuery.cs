// <copyright file="ListPpeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Lists the items of the register by serial code.
/// </summary>
/// <param name="Category">Only this category.</param>
/// <param name="Size">Only this size.</param>
/// <param name="Status">Only this status.</param>
/// <param name="Search">A text of the serial code, brand, model or batch number.</param>
public sealed record ListPpeQuery(string? Category, string? Size, string? Status, string? Search) : IRequest<IReadOnlyList<PpeDto>>;
