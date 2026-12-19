// <copyright file="ListTagsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the tags of the company by name.</summary>
public sealed record ListTagsQuery : IRequest<IReadOnlyList<DmsTagItemDto>>;
