// <copyright file="DossierSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Everything the request, its PDF and its bundle are rendered from, frozen when the dossier is generated.</summary>
/// <param name="AsOf">The day the claim was calculated to.</param>
/// <param name="Creditor">The company.</param>
/// <param name="Debtor">The customer.</param>
/// <param name="Claims">The invoices claimed.</param>
/// <param name="Notices">The dunning notices sent for them.</param>
/// <param name="InterestBasis">The basis the interest was calculated on.</param>
public sealed record DossierSnapshot(
    DateOnly AsOf,
    DossierParty Creditor,
    DossierParty Debtor,
    IReadOnlyList<DossierClaim> Claims,
    IReadOnlyList<DossierNoticeEntry> Notices,
    string InterestBasis);
