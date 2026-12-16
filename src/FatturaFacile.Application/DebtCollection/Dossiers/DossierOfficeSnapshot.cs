// <copyright file="DossierOfficeSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>The enforcement office of a dossier, as it was when the dossier was generated.</summary>
/// <param name="Name">The name.</param>
/// <param name="Address">The street address.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Canton">The canton.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record DossierOfficeSnapshot(string Name, string? Address, string? PostalCode, string? City, string? Canton, string? Email);
