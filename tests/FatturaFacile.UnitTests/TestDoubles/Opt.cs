// <copyright file="Opt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds the <see cref="Optional{T}"/> values of the command initializers.
/// </summary>
public static class Opt
{
    public static Optional<string?> S(string? value) => new(value);

    public static Optional<int?> I(int? value) => new(value);

    public static Optional<bool?> B(bool? value) => new(value);

    public static Optional<DateTime?> D(DateTime? value) => new(value);

    public static Optional<IReadOnlyList<string>?> L(params string[]? values) => new(values);
}
