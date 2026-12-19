// <copyright file="GetDocumentVersionFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the file of a version, to download it or to show it in the browser.</summary>
/// <param name="Id">The document.</param>
/// <param name="VersionId">The version.</param>
/// <param name="Inline">True to show the file in the browser instead of downloading it.</param>
public sealed record GetDocumentVersionFileQuery(Guid Id, Guid VersionId, bool Inline) : IRequest<DmsFileDto>;
