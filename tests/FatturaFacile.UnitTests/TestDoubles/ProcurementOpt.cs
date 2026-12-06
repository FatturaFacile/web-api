// <copyright file="ProcurementOpt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds the <see cref="Optional{T}"/> values of the procurement command initializers (identifiers, decimals and days).
/// </summary>
public static class ProcurementOpt
{
    public static Optional<Guid?> G(Guid? value) => new(value);

    public static Optional<decimal?> M(decimal? value) => new(value);

    public static Optional<DateOnly?> Day(string? text) => new(text is null ? null : TestDays.Of(text));
}
