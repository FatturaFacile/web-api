// <copyright file="DownloadChildcareDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Downloads the file of a document.</summary>
/// <param name="DocumentId">The document.</param>
public sealed record DownloadChildcareDocumentQuery(Guid DocumentId) : IRequest<ChildcareFileDto>;
