// <copyright file="PgReply.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Observability;

/// <summary>What the scripted PostgreSQL server answers to one statement: rows, or an error.</summary>
/// <param name="Types">The type object identifiers of the columns.</param>
/// <param name="Rows">The rows.</param>
/// <param name="SqlState">The state of the error, when the statement fails.</param>
public sealed record PgReply(IReadOnlyList<int> Types, IReadOnlyList<object?[]> Rows, string? SqlState)
{
    public const int BigIntOid = 20;
    public const int IntOid = 23;
    public const int TextOid = 25;
    public const int DoubleOid = 701;

    public static PgReply Table(IReadOnlyList<int> types, params object?[][] rows) => new(types, rows, SqlState: null);

    public static PgReply Error(string sqlState) => new([], [], sqlState);
}
