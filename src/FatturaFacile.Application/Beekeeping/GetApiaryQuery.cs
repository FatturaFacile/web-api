// <copyright file="GetApiaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// One apiary with its number of hives.
/// </summary>
/// <param name="Id">The apiary.</param>
public sealed record GetApiaryQuery(Guid Id) : IQuery<ApiaryDto>;
