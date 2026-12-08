// <copyright file="ListFpaDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Lists the envelopes, newest first.
/// </summary>
/// <param name="Direction">Restricts to one direction.</param>
/// <param name="Status">Restricts to one status.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 25 when not given.</param>
public sealed record ListFpaDocumentsQuery(string? Direction, string? Status, int? Page, int? PerPage) : IRequest<FpaDocumentPage>;
