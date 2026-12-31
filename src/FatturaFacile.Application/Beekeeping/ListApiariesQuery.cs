// <copyright file="ListApiariesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The apiaries of the tenant by code, with their number of hives.
/// </summary>
public sealed record ListApiariesQuery : IQuery<IReadOnlyList<ApiaryDto>>;
