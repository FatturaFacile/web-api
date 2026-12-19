// <copyright file="JobOfferLetter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Writes the text of a job offer letter in the language of the candidate.</summary>
public static class JobOfferLetter
{
    private static readonly Dictionary<string, string[]> Texts = new(StringComparer.Ordinal)
    {
        ["it"] =
        [
            "Gentile {0},",
            "siamo lieti di offrirle la posizione \"{0}\" con inizio il {1}.",
            "Retribuzione annua lorda: {0} {1}.",
            "Tipo di impiego: {0}, contratto: {1}, {2} ore settimanali, periodo di prova: {3} mesi.",
            "L'offerta è valida fino al {0}.",
            "Cordiali saluti",
        ],
        ["de"] =
        [
            "Guten Tag {0},",
            "wir freuen uns, Ihnen die Stelle \"{0}\" mit Beginn am {1} anzubieten.",
            "Jahresbruttogehalt: {0} {1}.",
            "Anstellungsart: {0}, Vertrag: {1}, {2} Wochenstunden, Probezeit: {3} Monate.",
            "Das Angebot ist gültig bis {0}.",
            "Freundliche Grüsse",
        ],
        ["fr"] =
        [
            "Bonjour {0},",
            "nous avons le plaisir de vous proposer le poste « {0} » à partir du {1}.",
            "Salaire annuel brut : {0} {1}.",
            "Type d'emploi : {0}, contrat : {1}, {2} heures par semaine, période d'essai : {3} mois.",
            "L'offre est valable jusqu'au {0}.",
            "Meilleures salutations",
        ],
        ["en"] =
        [
            "Dear {0},",
            "we are pleased to offer you the position \"{0}\" starting on {1}.",
            "Gross annual salary: {0} {1}.",
            "Employment type: {0}, contract: {1}, {2} hours per week, probation: {3} months.",
            "The offer is valid until {0}.",
            "Kind regards",
        ],
    };

    /// <summary>Writes the letter.</summary>
    /// <param name="offer">The offer.</param>
    /// <param name="candidateName">The full name of the candidate.</param>
    /// <param name="jobTitle">The title of the position.</param>
    /// <returns>The text of the letter.</returns>
    public static string Render(JobOffer offer, string candidateName, string jobTitle)
    {
        ArgumentNullException.ThrowIfNull(offer);
        var text = Texts[RecruitingLocales.LanguageOf(offer.Locale)];
        var culture = CultureInfo.InvariantCulture;
        var lines = new List<string>
        {
            string.Format(culture, text[0], candidateName),
            string.Format(culture, text[1], jobTitle, offer.StartDate.ToString("yyyy-MM-dd", culture)),
            string.Format(culture, text[2], offer.ProposedSalary.ToString("0.00", culture), offer.Currency),
            string.Format(culture, text[3], offer.EmploymentType, offer.ContractType, offer.WeeklyHours.ToString("0.##", culture), offer.ProbationMonths.ToString(culture)),
        };
        if (offer.ValidUntil is { } validUntil)
        {
            lines.Add(string.Format(culture, text[4], validUntil.ToString("yyyy-MM-dd", culture)));
        }

        lines.Add(text[5]);
        return string.Join("\n\n", lines);
    }
}
