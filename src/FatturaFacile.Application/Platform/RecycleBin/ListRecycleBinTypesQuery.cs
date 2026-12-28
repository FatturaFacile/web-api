// <copyright file="ListRecycleBinTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Lists the types of the recycle bin with their counts.</summary>
public sealed record ListRecycleBinTypesQuery : IRequest<IReadOnlyList<RecycleBinTypeDto>>;
