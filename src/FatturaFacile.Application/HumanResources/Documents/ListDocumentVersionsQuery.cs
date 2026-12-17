// <copyright file="ListDocumentVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Lists every version of a document, oldest first.</summary>
/// <param name="Id">Any version of the document.</param>
public sealed record ListDocumentVersionsQuery(Guid Id) : IRequest<IReadOnlyList<EmployeeDocumentDto>>;
