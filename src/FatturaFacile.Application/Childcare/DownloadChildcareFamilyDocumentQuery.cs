// <copyright file="DownloadChildcareFamilyDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Downloads a document of a child of the guardian.</summary>
/// <param name="Token">The personal token of the guardian.</param>
/// <param name="DocumentId">The document.</param>
public sealed record DownloadChildcareFamilyDocumentQuery(string? Token, Guid DocumentId) : IRequest<ChildcareFileDto>;
