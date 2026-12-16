// <copyright file="CreditActionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The kinds of action done on a collection case.</summary>
public static class CreditActionTypes
{
    /// <summary>A step of the dunning strategy.</summary>
    public const string DunningStep = "dunning_step";

    /// <summary>A phone call.</summary>
    public const string Call = "call";

    /// <summary>An e-mail.</summary>
    public const string Email = "email";

    /// <summary>A letter.</summary>
    public const string Letter = "letter";

    /// <summary>A visit.</summary>
    public const string Visit = "visit";

    /// <summary>A legal action.</summary>
    public const string Legal = "legal";

    /// <summary>A note.</summary>
    public const string Note = "note";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [DunningStep, Call, Email, Letter, Visit, Legal, Note];

    /// <summary>Gets the kinds a collector records by hand: every kind but the dunning steps.</summary>
    public static IReadOnlyList<string> Manual { get; } = [Call, Email, Letter, Visit, Legal, Note];
}
