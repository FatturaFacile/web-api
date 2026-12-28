// <copyright file="ListSuperIntakesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The super intakes, latest harvest first.
/// </summary>
/// <param name="PendingOnly">Whether to keep only the intakes not yet extracted.</param>
public sealed record ListSuperIntakesQuery(bool PendingOnly) : IQuery<IReadOnlyList<SuperIntakeDto>>;
