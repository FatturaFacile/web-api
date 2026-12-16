// <copyright file="DossierParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>The creditor or the debtor of an enforcement request, as they were when the dossier was generated.</summary>
/// <param name="Name">The name.</param>
/// <param name="Uid">The business identification number (UID), if known.</param>
/// <param name="Street">The street and the house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Canton">The canton, if known.</param>
/// <param name="Country">The country.</param>
public sealed record DossierParty(string Name, string? Uid, string Street, string PostalCode, string City, string? Canton, string? Country);
