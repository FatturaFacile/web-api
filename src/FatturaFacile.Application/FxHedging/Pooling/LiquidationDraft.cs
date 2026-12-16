// <copyright file="LiquidationDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The note of a participant as it is worked out, before it is booked or shown.</summary>
/// <param name="Participant">The participant.</param>
/// <param name="Statement">The scalar statement of the quarter.</param>
/// <param name="NoteType">The type of the note, see <see cref="FxLiquidationStatuses"/>.</param>
/// <param name="NoteNumber">The number of the note.</param>
/// <param name="Withholding">The withholding tax on the net interest.</param>
/// <param name="Status">The worst safe harbour status of the participant.</param>
/// <param name="Verdicts">The verdict of each leg that carried a balance, by leg.</param>
public sealed record LiquidationDraft(
    FxCashPoolParticipant Participant,
    FxScalarStatement Statement,
    string NoteType,
    string NoteNumber,
    FxWithholding Withholding,
    string Status,
    IReadOnlyDictionary<string, FxSafeHarbourVerdict> Verdicts);
