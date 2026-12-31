// <copyright file="ListPlaceholdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the placeholders of templates.</summary>
public sealed record ListPlaceholdersQuery : IRequest<IReadOnlyList<PlaceholderDto>>;
