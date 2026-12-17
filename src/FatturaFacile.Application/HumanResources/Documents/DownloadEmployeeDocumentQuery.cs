// <copyright file="DownloadEmployeeDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Downloads the file of a document.</summary>
/// <param name="Id">The document.</param>
public sealed record DownloadEmployeeDocumentQuery(Guid Id) : IRequest<EmployeeDocumentContent>;
