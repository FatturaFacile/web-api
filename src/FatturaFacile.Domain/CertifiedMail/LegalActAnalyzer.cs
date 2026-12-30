// <copyright file="LegalActAnalyzer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Deterministic legal reader of certified mail in Italian, German, French and English: language, kind of act, authority,
/// fiscal identifiers, case number, IBANs, largest amount and the terms of the act.
/// </summary>
public static class LegalActAnalyzer
{
    private const int CategoryThreshold = 3;

    private static readonly string[] SwissLanguages = ["de", "fr"];

    private static readonly string[] MonthWords = ["MESI", "MONATEN", "MONATE", "MOIS", "MONTHS"];

    private static readonly string[] SwissCurrencyWords = ["CHF", "FR", "SFR", "FRANCHI", "FRANCS", "FRANKEN"];

    private static readonly string[] EuroWords = ["EUR", "EURO", "€"];

    private static readonly string[] IbanCountries = ["IT", "CH", "LI", "DE", "FR", "AT"];

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

    private static readonly (string Category, (Regex Pattern, int Weight)[] Entries)[] LexiconTable =
    [
        Lexicon(CertifiedMailVocabulary.DebtEnforcement, "precetto esecutivo:5;atto di precetto:4;\\bprecetto\\b:2;ufficio (?:di )?esecuzion:4;ufficio esecuzioni e fallimenti:4;zahlungsbefehl:5;betreibungsamt:4;rechtsvorschlag:4;betreibung(?:s)?[- ]?(?:nr|nummer):3;schkg:2;commandement de payer:5;office des poursuites:4;poursuite n:3;opposizione al precetto:4;enforcement order:3;payment order:2"),
        Lexicon(CertifiedMailVocabulary.Garnishment, "pignoramento presso terzi:6;atto di pignoramento:4;\\bpignoramento\\b:3;dichiarazione del terzo:3;terzo pignorato:4;lohnpf[äa]ndung:5;forderungspf[äa]ndung:5;pf[äa]ndung:3;saisie-attribution:5;saisie sur salaire:5;\\bsaisie\\b:3;tiers saisi:4;garnishment:4;attachment order:3;art\\.? ?72-?bis:4"),
        Lexicon(CertifiedMailVocabulary.TaxAssessment, "cartella (?:esattoriale|di pagamento):6;avviso di accertamento:6;avviso di liquidazione:4;avviso bonario:4;iscrizione a ruolo:4;agenzia delle entrate:2;riscossione:2;accertamento (?:fiscale|esecutivo):4;steuerveranlagung:5;veranlagungsverf[üu]gung:5;steuerrechnung:4;d[ée]cision de taxation:5;bordereau d.imp[ôo]t:4;tax assessment:5;notice of assessment:5;accertamento:2"),
        Lexicon(CertifiedMailVocabulary.CourtSummons, "decreto ingiuntivo:6;atto di citazione:5;citazione in giudizio:5;convocazione in udienza:4;udienza:2;tribunale:1;decreto:1;vorladung:5;\\bklage\\b:3;gericht:2;citation [àa] comparaître:5;assignation:4;tribunal:1;summons:5;court order:3"),
        Lexicon(CertifiedMailVocabulary.FormalNotice, "diffida ad adempiere:6;\\bdiffida\\b:4;messa in mora:5;intimazione di pagamento:4;sollecito di pagamento:3;letzte mahnung:5;\\bmahnung\\b:4;mise en demeure:5;formal notice:4;demand letter:4;final demand:4"),
        Lexicon(CertifiedMailVocabulary.ContractTermination, "\\bdisdetta\\b:5;recesso dal contratto:5;risoluzione del contratto:4;\\brecesso\\b:2;k[üu]ndigung:5;r[ée]siliation:5;termination of (?:the )?(?:contract|agreement):5;notice of termination:5;cancellazione del contratto:3"),
        Lexicon(CertifiedMailVocabulary.AuthorityRequest, "richiesta (?:di )?(?:dati|informazioni|documentazione|chiarimenti):5;invito a comparire:4;questionario:3;guardia di finanza:3;verifica fiscale:3;auskunftsbegehren:5;auskunftsersuchen:5;editionsverf[üu]gung:5;demande de renseignements:5;request for information:5;information request:4;richiesta di documentazione:4"),
        Lexicon(CertifiedMailVocabulary.PublicTender, "bando di gara:6;gara d.appalto:5;invito a presentare (?:l.)?offerta:5;procedura (?:negoziata|aperta|ristretta):3;ausschreibung:5;\\bsubmission\\b:3;appel d.offres:5;call for tenders?:5;request for proposals?:4;\\bcig\\b:2;lettera d.invito:3"),
    ];

    private static readonly (string Language, HashSet<string> Words)[] StopWords =
    [
        ("it", Words("il lo la di che e per con del della dei non una sono entro giorni ai sensi alla dal")),
        ("de", Words("der die das und ist nicht mit von zu den dem des ein eine innert tagen sie wir auf für")),
        ("fr", Words("le la les de des du et est pour dans une un que qui jours délai vous nous sur au")),
        ("en", Words("the and of to is in for with that this within days you we on be are by from shall")),
    ];

    private static readonly Regex SwissMarker = Create(@"\bCHF\b|\bFr\.\s?\d|CHE[-\s]?\d{3}|schkg|betreibungsamt|zahlungsbefehl|office des poursuites|ufficio (?:di )?esecuzion|incamail|privasphere|kanton|canton|cantonal|rechtsvorschlag|\bLP\b|poursuite");

    private static readonly Regex ItalianMarker = Create(@"\bEUR\b|€|agenzia delle entrate|codice fiscale|partita iva|\bp\.?\s?iva\b|c\.p\.c|d\.p\.r|d\.lgs|tribunale|\bpec\b|guardia di finanza|decreto ingiuntivo|cartella");

    private static readonly Regex CheUid = Create(@"\bCHE[-\s]?(\d{3})\.?(\d{3})\.?(\d{3})(?:\s?(?:MWST|TVA|IVA))?\b");

    private static readonly Regex VatIt = Create(@"(?:P\.?\s?IVA|partita\s+iva|VAT|MWST|TVA)\D{0,15}(?:IT)?\s?(\d{11})\b");

    private static readonly Regex FiscalCode = Create(@"\b[A-Z]{6}\d{2}[A-EHLMPR-T]\d{2}[A-Z]\d{3}[A-Z]\b");

    private static readonly Regex IbanPattern = new(@"\b([A-Z]{2}\d{2}(?:\s?[A-Z0-9]{4}){3,7}(?:\s?[A-Z0-9]{1,3})?)\b", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, Timeout);

    private static readonly Regex TermTrigger = Create("entro|termine|perentori|non oltre|dalla notifica|dal ricevimento|dalla ricezione|opposizione|ricorso|decorrenti|innert|innerhalb|binnen|frist|rechtsvorschlag|einsprache|beschwerde|nach zustellung|ab zustellung|dans les|dans un d[ée]lai|d[ée]lai|opposition|recours|d[èe]s la|[àa] compter|within|no later than|deadline|period of|from (?:the )?(?:date of )?(?:receipt|notification|service)");

    private static readonly Regex TermNumber = Create(@"(\d{1,3})\s*(giorni|gg\.?|mesi|tagen|tage|monaten|monate|jours|mois|days|months)\b");

    private static readonly Regex CaseReferencePattern = Create(
        @"(?<!\p{L})(?:numero\s+(?:di\s+)?(?:pratica|protocollo|esecuzione|procedura|ruolo)|n\.?\s*pratica|pratica\s+n\.?|protocollo\s+n\.?|prot\.?|n\.?\s*atto|atto\s+n\.?|cartella(?:\s+di\s+pagamento)?\s+n\.?|avviso(?:\s+di\s+\w+)?\s+n\.?|r\.?g\.?\s+n\.?|betreibung(?:s)?[-\s]?(?:nr|nummer)\.?|verfahrens?[-\s]?(?:nr|nummer)\.?|aktenzeichen|gesch[äa]ftsnummer|zeichen|n[°o]\s*(?:de\s+)?(?:poursuite|dossier)|poursuite\s+n[°o]\.?|num[ée]ro\s+de\s+(?:poursuite|dossier)|case\s+(?:no\.?|number)|reference\s+(?:no\.?|number)|ref\.?)\s*[:.]?\s*((?=[A-Z0-9\/\-.]*\d)[A-Z0-9][A-Z0-9\/\-.]{2,30}(?: \d{3,})*)");

    private static readonly string[] Authorities =
    [
        "Agenzia delle Entrate[- ]Riscossione", "Agenzia delle Entrate", "Guardia di Finanza", "INPS", "INAIL",
        @"Tribunale (?:ordinario |civile )?di [A-ZÀ-Ü][\p{L}']+(?: [A-ZÀ-Ü][\p{L}']+)?", @"Corte d'Appello di [A-ZÀ-Ü][\p{L}']+",
        @"Prefettura di [A-ZÀ-Ü][\p{L}']+", @"Procura della Repubblica[^\n,.]{0,40}",
        @"Ufficio (?:di )?Esecuzion[ei](?: e Fallimenti)?(?: (?:di|del distretto di) [A-ZÀ-Ü][\p{L}']+)?", @"Betreibungsamt [A-ZÄÖÜ][\p{L}\- ]{2,30}",
        @"Office des poursuites (?:de |du |d')?[A-ZÀ-Ü][\p{L}\- ]{2,30}", "Amministrazione cantonale delle contribuzioni",
        @"Steuerverwaltung(?: des Kantons)?(?: [A-ZÄÖÜ][\p{L}\-]+)?", @"Administration fiscale(?: cantonale)?(?: de [A-ZÀ-Ü][\p{L}\-]+)?",
        @"Camera di Commercio(?: di [A-ZÀ-Ü][\p{L}']+)?", @"Comune di [A-ZÀ-Ü][\p{L}']+", @"Regione [A-ZÀ-Ü][\p{L}']+",
        @"Amtsgericht [A-ZÄÖÜ][\p{L}\-]+", @"Bezirksgericht [A-ZÄÖÜ][\p{L}\-]+", @"Tribunal (?:de |du )?[A-ZÀ-Ü][\p{L}\- ]{2,30}",
    ];

    private static readonly Regex[] AmountPrefix =
    [
        Create(@"\b(EUR|CHF|Fr\.|SFr\.?)\s?(\d{1,3}(?:[.,'’ ]\d{3})+(?:[.,]\d{1,2})?|\d+(?:[.,]\d{1,2})?)(?:\.-)?"),
        Create(@"(€)\s?(\d{1,3}(?:[.,'’ ]\d{3})+(?:[.,]\d{1,2})?|\d+(?:[.,]\d{1,2})?)(?:\.-)?"),
    ];

    private static readonly Regex AmountSuffix = Create(@"(\d{1,3}(?:[.,'’ ]\d{3})+(?:[.,]\d{1,2})?|\d+(?:[.,]\d{1,2})?)(?:\.-)?\s?(EUR|CHF|euro|€|franchi|francs|Franken)");

    /// <summary>Reads a message.</summary>
    /// <param name="text">Body and attachment text.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="hint">Jurisdiction of the mailbox, used when the text does not decide.</param>
    /// <returns>The analysis.</returns>
    public static LegalActAnalysis Analyze(string text, string? subject, string? hint)
    {
        ArgumentNullException.ThrowIfNull(text);
        var body = Normalize((subject is null ? text : subject + "\n" + text).Trim());
        var language = DetectLanguage(body);
        var jurisdiction = DetectJurisdiction(body, language, hint);
        var (category, confidence, matched) = Classify(body);
        var (amount, currency) = Amount(body, jurisdiction);
        return new LegalActAnalysis(
            language,
            jurisdiction,
            category,
            confidence,
            Authority(body),
            TaxIds(body),
            Ibans(body),
            CaseReference(body),
            amount,
            currency,
            Summary(text),
            Clauses(body, category, jurisdiction),
            matched);
    }

    private static Regex Create(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout);

    private static (string Category, (Regex Pattern, int Weight)[] Entries) Lexicon(string category, string entries) =>
        (category, [.. entries.Split(';').Select(Entry)]);

    private static (Regex Pattern, int Weight) Entry(string term)
    {
        var colon = term.AsSpan().LastIndexOf(':');
        return (Create(term[..colon]), int.Parse(term.AsSpan(colon + 1), CultureInfo.InvariantCulture));
    }

    private static HashSet<string> Words(string list) => new(list.Split(' '), StringComparer.Ordinal);

    private static string Normalize(string text) =>
        Regex.Replace(
            text.Replace('\u00A0', ' ').Replace("\u200B", string.Empty, StringComparison.Ordinal).Replace("\r", string.Empty, StringComparison.Ordinal),
            "[ \t]+",
            " ",
            RegexOptions.ExplicitCapture,
            Timeout);

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ", RegexOptions.ExplicitCapture, Timeout).Trim();

    private static string Cap(string text, int length) => text.Length > length ? text[..(length - 3)] + "..." : text;

    private static string DetectLanguage(string text)
    {
        // A Swiss company number is no word: its "CHE" would count as the Italian "che"
#pragma warning disable CA1308 // The stop words are lower case.
        var tokens = Regex.Split(CheUid.Replace(text, " ").ToLowerInvariant(), @"[^\p{L}]+", RegexOptions.ExplicitCapture, Timeout);
#pragma warning restore CA1308
        var (language, count) = StopWords
            .Select(s => (s.Language, Count: tokens.Count(s.Words.Contains)))
            .OrderByDescending(s => s.Count)
            .First();
        return count == 0 ? "it" : language;
    }

    private static string DetectJurisdiction(string text, string language, string? hint)
    {
        var swiss = SwissMarker.Count(text);
        var italian = ItalianMarker.Count(text);
        var byLanguage = SwissLanguages.Contains(language, StringComparer.Ordinal) ? CertifiedMailVocabulary.Switzerland : CertifiedMailVocabulary.Italy;
        var marked = swiss > italian ? CertifiedMailVocabulary.Switzerland : CertifiedMailVocabulary.Italy;
        return swiss == italian ? hint ?? byLanguage : marked;
    }

    private static (string Category, decimal Confidence, IReadOnlyList<string> Matched) Classify(string text)
    {
        var best = LexiconTable
            .Select(entry =>
            {
                var hits = entry.Entries.Select(e => (Match: e.Pattern.Match(text), e.Weight)).Where(h => h.Match.Success).ToList();
#pragma warning disable CA1308 // Matched words are shown lower case.
                return (entry.Category, Score: hits.Sum(h => h.Weight), Words: hits.Select(h => h.Match.Value.ToLowerInvariant()).Distinct(StringComparer.Ordinal).ToList());
#pragma warning restore CA1308
            })
            .OrderByDescending(s => s.Score)
            .First();
        return best.Score < CategoryThreshold
            ? (CertifiedMailVocabulary.OrdinaryCommunication, 0.5m, [])
            : (best.Category, Math.Round(best.Score / (best.Score + 2m), 3, MidpointRounding.AwayFromZero), best.Words);
    }

    private static (decimal? Amount, string? Currency) Amount(string text, string jurisdiction)
    {
        var (amount, currency) = AmountPrefix.SelectMany(r => r.Matches(text).Select(m => (Number: m.Groups[2].Value, Token: m.Groups[1].Value)))
            .Concat(AmountSuffix.Matches(text).Select(m => (Number: m.Groups[1].Value, Token: m.Groups[2].Value)))
            .Select(m => (Value: ParseNumber(m.Number), Currency: CurrencyCode(m.Token, jurisdiction)))
            .Where(m => m.Value is > 0m and < 1_000_000_000_000m)
            .OrderByDescending(m => m.Value)
            .FirstOrDefault();
        return amount is { } value ? (Math.Round(value, 2, MidpointRounding.AwayFromZero), currency) : (null, null);
    }

    private static string CurrencyCode(string token, string jurisdiction)
    {
        var code = token.Trim('.', ' ');
        if (SwissCurrencyWords.Contains(code, StringComparer.OrdinalIgnoreCase))
        {
            return "CHF";
        }

        var local = string.Equals(jurisdiction, CertifiedMailVocabulary.Switzerland, StringComparison.Ordinal) ? "CHF" : "EUR";
        return EuroWords.Contains(code, StringComparer.OrdinalIgnoreCase) ? "EUR" : local;
    }

    private static decimal? ParseNumber(string raw)
    {
        var text = raw.Replace("’", string.Empty, StringComparison.Ordinal).Replace("'", string.Empty, StringComparison.Ordinal).Replace(" ", string.Empty, StringComparison.Ordinal);
        var separator = text.LastIndexOfAny(['.', ',']);
        var decimals = separator < 0 ? 0 : text.Length - separator - 1;
        var whole = decimals is 1 or 2 ? text[..separator] : text;
        var normalized = whole.Replace(".", string.Empty, StringComparison.Ordinal).Replace(",", string.Empty, StringComparison.Ordinal);
        if (decimals is 1 or 2)
        {
            normalized += "." + text[(separator + 1)..];
        }

        return decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) ? value : null;
    }

    private static List<string> TaxIds(string text) =>
        [
            .. CheUid.Matches(text).Select(m => $"CHE-{m.Groups[1].Value}.{m.Groups[2].Value}.{m.Groups[3].Value}")
            .Concat(VatIt.Matches(text).Select(m => "IT" + m.Groups[1].Value))
            .Concat(FiscalCode.Matches(text).Select(m => m.Value.ToUpperInvariant()))
            .Distinct(StringComparer.Ordinal),
        ];

    private static List<string> Ibans(string text) =>
        [
            .. IbanPattern.Matches(text)
            .Select(m => m.Groups[0].Value.Replace(" ", string.Empty, StringComparison.Ordinal).Replace("\n", string.Empty, StringComparison.Ordinal))
            .Where(i => i.Length is >= 15 and <= 34 && IbanCountries.Contains(i[..2], StringComparer.Ordinal))
            .Distinct(StringComparer.Ordinal),
        ];

    private static string? CaseReference(string text)
    {
        var match = CaseReferencePattern.Match(text);
        return match.Success ? match.Groups[^1].Value.TrimEnd('.', '-', '/') : null;
    }

    private static string? Authority(string text)
    {
        var exact = Authorities
            .Select(p => Regex.Match(text, p, RegexOptions.CultureInvariant, Timeout))
            .Where(m => m.Success)
            .OrderBy(m => m.Index)
            .FirstOrDefault();
        exact ??= Authorities
            .Select(p => Regex.Match(text, p, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout))
            .Where(m => m.Success)
            .OrderBy(m => m.Index)
            .FirstOrDefault();
        return exact?.Value.Trim();
    }

    private static List<DeadlineClause> Clauses(string text, string category, string jurisdiction)
    {
        var clauses = new List<DeadlineClause>();
        var seen = new HashSet<(int, string)>();
        foreach (Match match in TermNumber.Matches(text))
        {
            var excerpt = SentenceAround(text, match.Index, match.Length);
            if (!TermTrigger.IsMatch(excerpt))
            {
                continue;
            }

            var value = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            var unit = MonthWords.Contains(match.Groups[2].Value, StringComparer.OrdinalIgnoreCase)
                ? CertifiedMailVocabulary.Months
                : CertifiedMailVocabulary.Days;
            if (value >= 1 && seen.Add((value, unit)))
            {
                clauses.Add(new DeadlineClause(excerpt, value, unit, "explicit_clause", jurisdiction, Immediate: false, Explicit: true));
            }
        }

        return clauses.Count > 0 ? clauses : StatutoryDefault(text, category, jurisdiction);
    }

    private static List<DeadlineClause> StatutoryDefault(string text, string category, string jurisdiction)
    {
        var excerpt = Cap(Collapse(text), 240);
        var italian = string.Equals(jurisdiction, CertifiedMailVocabulary.Italy, StringComparison.Ordinal);
        (int? Days, string? Rule, bool Immediate) term = category switch
        {
            CertifiedMailVocabulary.DebtEnforcement => (10, italian ? "it_cpc_art480_precetto_10d" : "ch_schkg_art74_rechtsvorschlag_10d", false),
            CertifiedMailVocabulary.Garnishment => (null, "garnishment_immediate_effect", true),
            CertifiedMailVocabulary.TaxAssessment => italian ? (60, "it_dlgs546_art21_ricorso_60d", false) : (30, "ch_dbg_art132_einsprache_30d", false),
            CertifiedMailVocabulary.CourtSummons when italian && text.Contains("decreto ingiuntivo", StringComparison.OrdinalIgnoreCase) => (40, "it_cpc_art641_opposizione_decreto_40d", false),
            CertifiedMailVocabulary.FormalNotice when italian => (15, "it_cc_art1454_diffida_15d", false),
            _ => (null, null, false),
        };
        return term.Rule is null
            ? []
            : [new DeadlineClause(excerpt, term.Days, CertifiedMailVocabulary.Days, term.Rule, jurisdiction, term.Immediate, Explicit: false)];
    }

    private static string SentenceAround(string text, int index, int length)
    {
        var newline = text.AsSpan(0, index).LastIndexOf('\n');
        var dot = index >= 2 ? text.LastIndexOf(". ", index - 1, index, StringComparison.Ordinal) : -1;
        var start = Math.Max(newline < 0 ? 0 : newline + 1, dot < 0 ? 0 : dot + 2);
        var after = index + length;
        var end = text.AsSpan(after).IndexOf('\n');
        end = end < 0 ? -1 : end + after;
        end = end < 0 ? text.Length : end;
        var stop = text.IndexOf(". ", after, StringComparison.Ordinal);
        if (stop >= 0)
        {
            end = Math.Min(end, stop + 1);
        }

        return Cap(text[start..Math.Max(end, after)].Trim(), 320);
    }

    private static string Summary(string text)
    {
        var clean = Regex.Replace(
            Collapse(text),
            @"^(?:egregio|spett\.?le|gentile|sehr geehrte[r]?|madame|monsieur|dear)[^.]{0,80}[,:]\s*",
            string.Empty,
            RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture,
            Timeout);
        var sentences = Regex.Split(clean, @"(?<=[.!?])\s+", RegexOptions.ExplicitCapture, Timeout);
        return Cap(string.Join(' ', sentences.Take(2)).Trim(), 400);
    }
}
