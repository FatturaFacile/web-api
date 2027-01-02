// <copyright file="LexiconSentimentAnalyzer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Offline lexicon sentiment (it, en, de, fr) with theme detection. Deterministic, so the reports are reproducible.
/// </summary>
public static class LexiconSentimentAnalyzer
{
    private static readonly HashSet<string> Positive = Words(
        "ottimo eccellente bravo veloce rapido gentile professionale perfetto soddisfatto grazie cortese preciso great excellent good fast quick helpful "
        + "friendly professional perfect satisfied thanks smooth easy ausgezeichnet gut schnell freundlich hilfsbereit zufrieden danke einfach perfekt "
        + "bien rapide aimable serviable satisfait merci parfait simple");

    private static readonly HashSet<string> Negative = Words(
        "pessimo scarso lento ritardo problema insoddisfatto maleducato errore sbagliato caro deluso disastro rotto bad poor slow late delay problem "
        + "unsatisfied rude error wrong expensive disappointed disaster broken never schlecht langsam verspätet verspaetet unzufrieden unfreundlich fehler "
        + "falsch teuer enttäuscht enttaeuscht kaputt mauvais lent retard problème probleme insatisfait impoli erreur faux cher déçu decu cassé casse");

    private static readonly (string Topic, HashSet<string> Keywords)[] Topics =
    [
        ("delivery", Words("consegna spedizione delivery shipping lieferung versand livraison expédition")),
        ("price", Words("prezzo costo caro price cost expensive preis kosten teuer prix coût cher")),
        ("support", Words("assistenza supporto support help hilfe service aide")),
        ("quality", Words("qualità qualita difetto rotto quality defect broken qualität qualitaet kaputt qualité cassé")),
        ("speed", Words("veloce lento rapido ritardo fast slow late delay schnell langsam verspätet rapide lent retard")),
        ("communication", Words("comunicazione risposta communication response reply kommunikation antwort réponse reponse")),
        ("staff", Words("tecnico personale operatore technician staff agent techniker mitarbeiter technicien personnel")),
    ];

    /// <summary>Analyses a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The sentiment and the themes.</returns>
    public static SentimentAnalysis Analyze(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var separators = text.Where(c => !char.IsLetter(c)).Distinct().ToArray();
        var words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        var positive = words.Count(Positive.Contains) + Occurrences(text, "sehr gut") + Occurrences(text, "très bien");
        var negative = words.Count(Negative.Contains);
        var hits = positive + negative;
        var score = hits == 0 ? 0m : Math.Round((positive - negative) / (decimal)hits, 2, MidpointRounding.AwayFromZero);
        var label = score switch { >= 0.25m => "positive", <= -0.25m => "negative", _ => "neutral" };
        return new SentimentAnalysis(score, label, [.. Topics.Where(t => words.Any(t.Keywords.Contains)).Select(t => t.Topic)]);
    }

    private static HashSet<string> Words(string list) => new(list.Split(' ', StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);

    private static int Occurrences(string text, string phrase)
    {
        var count = 0;
        var index = text.IndexOf(phrase, StringComparison.OrdinalIgnoreCase);
        while (index >= 0)
        {
            count++;
            index = text.IndexOf(phrase, index + phrase.Length, StringComparison.OrdinalIgnoreCase);
        }

        return count;
    }
}
