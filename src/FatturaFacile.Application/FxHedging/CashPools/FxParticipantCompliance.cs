// <copyright file="FxParticipantCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The safe harbour status of the two legs of a participant.</summary>
/// <param name="Status">The worst status of the two legs.</param>
/// <param name="Lending">The verdict of the lending leg, or <see langword="null"/> when there is none.</param>
/// <param name="Borrowing">The verdict of the borrowing leg, or <see langword="null"/> when there is none.</param>
public sealed record FxParticipantCompliance(string Status, FxSafeHarbourVerdict? Lending, FxSafeHarbourVerdict? Borrowing);
