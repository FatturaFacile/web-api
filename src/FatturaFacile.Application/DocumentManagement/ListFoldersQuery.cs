// <copyright file="ListFoldersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the folders the caller may see, by name.</summary>
public sealed record ListFoldersQuery : IRequest<IReadOnlyList<DmsFolderDto>>;
