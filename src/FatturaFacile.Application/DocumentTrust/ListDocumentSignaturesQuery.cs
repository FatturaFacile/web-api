// <copyright file="ListDocumentSignaturesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the signatures of a document, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="DocumentId">The document (required).</param>
public sealed record ListDocumentSignaturesQuery(GridRequest Grid, Guid? DocumentId) : IRequest<GridResult<DocumentSignatureDto>>;
