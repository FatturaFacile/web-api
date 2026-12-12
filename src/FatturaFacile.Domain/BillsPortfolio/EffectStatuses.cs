// <copyright file="EffectStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// Where an effect stands (Laravel "EffectStatus") and the moves its state machine allows (Laravel "EffectStateMachine").
/// </summary>
public static class EffectStatuses
{
    /// <summary>In the vault.</summary>
    public const string InPortfolio = "IN_PORTAFOGLIO";

    /// <summary>Endorsed to a supplier.</summary>
    public const string Endorsed = "GIRATO_A_FORNITORE";

    /// <summary>Presented to the bank for discount.</summary>
    public const string Discounted = "PRESENTATO_ALLO_SCONTO";

    /// <summary>Presented to the bank subject to collection (SBF).</summary>
    public const string SubjectToCollection = "PRESENTATO_AL_SBF";

    /// <summary>Presented to the bank for credit after collection.</summary>
    public const string AfterCollection = "PRESENTATO_AL_DOPO_INCASSO";

    /// <summary>A cheque deposited at the bank.</summary>
    public const string Deposited = "VERSATO_IN_BANCA";

    /// <summary>Replaced by a renewal.</summary>
    public const string Renewed = "RINNOVATO";

    /// <summary>Collected.</summary>
    public const string Collected = "INCASSATO";

    /// <summary>Paid (payable effects).</summary>
    public const string Paid = "PAGATO";

    /// <summary>Recalled from the bank.</summary>
    public const string Recalled = "RICHIAMATO";

    /// <summary>Come back unpaid.</summary>
    public const string Unpaid = "INSOLUTO";

    /// <summary>Protested.</summary>
    public const string Protested = "PROTESTATO";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        InPortfolio, Endorsed, Discounted, SubjectToCollection, AfterCollection, Deposited, Renewed, Collected, Paid, Recalled, Unpaid, Protested,
    ];

    /// <summary>
    /// Gets the statuses an effect may move to. A receivable leaves the vault by endorsement, bank presentation, renewal or collection; what
    /// comes back from the bank is collected, recalled, unpaid or protested. A payable bill is paid, renewed or protested. The final states
    /// accept no move.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="direction">The direction of the effect.</param>
    /// <returns>The allowed statuses.</returns>
    public static IReadOnlyList<string> AllowedFrom(string from, string direction) =>
        string.Equals(direction, EffectDirections.Payable, StringComparison.Ordinal) ? PayableMoves(from) : ReceivableMoves(from);

    /// <summary>
    /// Tells whether an effect of a type may move between two statuses: cheques are never discounted, collected after or renewed, and
    /// bills are never deposited as cheques.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <param name="type">The kind of instrument.</param>
    /// <returns><see langword="true"/> when the move is allowed.</returns>
    public static bool CanMove(string from, string to, string type) =>
        AllowedFrom(from, EffectTypes.DirectionOf(type)).Contains(to, StringComparer.Ordinal) && TypeAccepts(type, to);

    /// <summary>Tells whether the effect is at the bank, so that it settles through its list.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when with the bank.</returns>
    public static bool IsWithBank(string status) => new[] { Discounted, SubjectToCollection, AfterCollection, Deposited }.Contains(status, StringComparer.Ordinal);

    /// <summary>Tells whether the effect came back unpaid or protested.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for unpaid and protested effects.</returns>
    public static bool IsException(string status) => new[] { Unpaid, Protested }.Contains(status, StringComparer.Ordinal);

    private static bool TypeAccepts(string type, string to) => to switch
    {
        Deposited => EffectTypes.IsCheck(type),
        Discounted or AfterCollection or Renewed => !EffectTypes.IsCheck(type),
        _ => true,
    };

    private static IReadOnlyList<string> PayableMoves(string from) => from switch
    {
        InPortfolio => [Paid, Renewed, Protested],
        Protested => [Paid, Renewed],
        _ => [],
    };

    private static IReadOnlyList<string> ReceivableMoves(string from) => from switch
    {
        InPortfolio => [Endorsed, Discounted, SubjectToCollection, AfterCollection, Deposited, Renewed, Collected],
        Unpaid => [Protested, Collected, Renewed],
        Protested => [Collected, Renewed],
        _ => AwayMoves(from),
    };

    private static IReadOnlyList<string> AwayMoves(string from)
    {
        string[] away = [Endorsed, Discounted, SubjectToCollection, AfterCollection, Deposited];
        return away.Contains(from, StringComparer.Ordinal) ? [Collected, Recalled, Unpaid, Protested] : [];
    }
}
