// <copyright file="BreachAuthorities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// The supervisory authorities a breach can be notified to (Laravel "BreachIncidentService::garante" and "fdpic").
/// </summary>
public static class BreachAuthorities
{
    private static readonly BreachAuthorityDto Garante = new(
        "IT_GDPR_Garante",
        "Garante per la protezione dei dati personali",
        "Art. 33 GDPR; Art. 34 GDPR (communication to data subjects when high risk)",
        "Online procedure for data breach notification of the Garante",
        ["nature of the breach", "categories and approximate number of data subjects and records", "DPO contact", "likely consequences", "measures taken or proposed"]);

    private static readonly BreachAuthorityDto Fdpic = new(
        "CH_nLPD_FDPIC",
        "FDPIC / IFPDT / EDÖB (Federal Data Protection and Information Commissioner)",
        "Art. 24 nLPD; Art. 15 ODPA (content of the notification)",
        "DataBreach portal of the FDPIC",
        ["nature of the breach", "time and duration", "categories of personal data and data subjects", "consequences including risks", "measures taken or planned"]);

    /// <summary>
    /// Gets the authorities a jurisdiction is notified to.
    /// </summary>
    /// <param name="jurisdiction">A <see cref="BreachJurisdictions"/> value.</param>
    /// <returns>The authorities.</returns>
    public static IReadOnlyList<BreachAuthorityDto> For(string jurisdiction) => jurisdiction switch
    {
        BreachJurisdictions.ItGdprGarante => [Garante],
        BreachJurisdictions.ChNlpdFdpic => [Fdpic],
        _ => [Garante, Fdpic],
    };
}
