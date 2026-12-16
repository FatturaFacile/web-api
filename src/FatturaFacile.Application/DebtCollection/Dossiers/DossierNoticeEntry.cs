// <copyright file="DossierNoticeEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>A dunning notice listed in the chronology of an enforcement request.</summary>
/// <param name="Number">The number of the notice.</param>
/// <param name="Level">The dunning level.</param>
/// <param name="IssuedOn">The date of issue.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Status">The status.</param>
/// <param name="Total">The total of the notice.</param>
/// <param name="Fee">The fee of the notice.</param>
public sealed record DossierNoticeEntry(string Number, int Level, DateOnly IssuedOn, string Channel, string Status, decimal Total, decimal Fee);
