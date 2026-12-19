// <copyright file="ListDuplicateDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the groups of documents whose current files have the same content.</summary>
public sealed record ListDuplicateDocumentsQuery : IRequest<IReadOnlyList<DmsDuplicateGroupDto>>;
