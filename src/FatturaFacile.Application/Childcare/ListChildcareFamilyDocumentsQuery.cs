// <copyright file="ListChildcareFamilyDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the documents of the children of the guardian.</summary>
/// <param name="Token">The personal token of the guardian.</param>
public sealed record ListChildcareFamilyDocumentsQuery(string? Token) : IRequest<IReadOnlyList<ChildcareFamilyDocumentDto>>;
