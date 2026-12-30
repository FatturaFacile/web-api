// <copyright file="ListChildcareChildDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the folder of a child, newest first.</summary>
/// <param name="ChildId">The child.</param>
public sealed record ListChildcareChildDocumentsQuery(Guid ChildId) : IRequest<IReadOnlyList<ChildcareChildDocumentDto>>;
