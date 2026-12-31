// <copyright file="GetLegalBookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Reads a book generated from the live records.</summary>
/// <param name="Book">members, volunteers, meetings or protocol.</param>
/// <param name="Year">The year.</param>
public sealed record GetLegalBookQuery(string Book, int? Year) : IRequest<LegalBookDto>;
