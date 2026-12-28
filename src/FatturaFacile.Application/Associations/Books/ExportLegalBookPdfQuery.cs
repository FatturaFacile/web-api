// <copyright file="ExportLegalBookPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Exports a book as PDF.</summary>
/// <param name="Book">members, volunteers, meetings or protocol.</param>
/// <param name="Year">The year.</param>
public sealed record ExportLegalBookPdfQuery(string Book, int? Year) : IRequest<AssociationFileDto>;
