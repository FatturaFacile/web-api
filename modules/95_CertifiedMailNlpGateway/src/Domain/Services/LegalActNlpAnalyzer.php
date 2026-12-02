<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Services;

use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\OffsetUnit;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\DeadlineClause;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\NlpAnalysis;

/**
 * Deterministic legal reader of certified mail in Italian, German, French and English: language, kind of act (weighted lexicon of the Italian and Swiss
 * legal formulas), issuing authority, fiscal identifiers (codice fiscale, P.IVA, UID-CHE), case or protocol number, IBANs, the largest monetary amount
 * (EUR, CHF) and the terms the act sets (explicit "entro 60 giorni", "innert 10 Tagen", "dans les 10 jours", "within 30 days", or the statutory term of the
 * kind of act). No network call and no external service: an optional enhancer may refine the result.
 */
final class LegalActNlpAnalyzer
{
    /**
     * Minimum lexicon score for an act to leave the ordinary category.
     */
    private const int CategoryThreshold = 3;

    /**
     * Lexicon of the legal formulas: category => [regex fragment => weight].
     *
     * @var array<string, array<string, int>>
     */
    private const array LEXICON = [
        'debt_enforcement_precetto' => [
            'precetto esecutivo' => 5, 'atto di precetto' => 4, '\bprecetto\b' => 2, 'ufficio (?:di )?esecuzion' => 4, 'ufficio esecuzioni e fallimenti' => 4,
            'zahlungsbefehl' => 5, 'betreibungsamt' => 4, 'rechtsvorschlag' => 4, 'betreibung(?:s)?[- ]?(?:nr|nummer)' => 3, 'schkg' => 2,
            'commandement de payer' => 5, 'office des poursuites' => 4, 'poursuite n' => 3, 'opposizione al precetto' => 4, 'enforcement order' => 3, 'payment order' => 2,
        ],
        'third_party_garnishment' => [
            'pignoramento presso terzi' => 6, 'atto di pignoramento' => 4, '\bpignoramento\b' => 3, 'dichiarazione del terzo' => 3, 'terzo pignorato' => 4,
            'lohnpf[äa]ndung' => 5, 'forderungspf[äa]ndung' => 5, 'pf[äa]ndung' => 3, 'saisie-attribution' => 5, 'saisie sur salaire' => 5, '\bsaisie\b' => 3, 'tiers saisi' => 4,
            'garnishment' => 4, 'attachment order' => 3, 'art\.? ?72-?bis' => 4,
        ],
        'tax_assessment_cartella' => [
            'cartella (?:esattoriale|di pagamento)' => 6, 'avviso di accertamento' => 6, 'avviso di liquidazione' => 4, 'avviso bonario' => 4, 'iscrizione a ruolo' => 4,
            'agenzia delle entrate' => 2, 'riscossione' => 2, 'accertamento (?:fiscale|esecutivo)' => 4, 'steuerveranlagung' => 5, 'veranlagungsverf[üu]gung' => 5, 'steuerrechnung' => 4,
            'd[ée]cision de taxation' => 5, 'bordereau d.imp[ôo]t' => 4, 'tax assessment' => 5, 'notice of assessment' => 5, 'accertamento' => 2,
        ],
        'court_summons_decree' => [
            'decreto ingiuntivo' => 6, 'atto di citazione' => 5, 'citazione in giudizio' => 5, 'convocazione in udienza' => 4, 'udienza' => 2, 'tribunale' => 1, 'decreto' => 1,
            'vorladung' => 5, '\bklage\b' => 3, 'gericht' => 2, 'citation [àa] comparaître' => 5, 'assignation' => 4, 'tribunal' => 1, 'summons' => 5, 'court order' => 3,
        ],
        'formal_notice_diffida' => [
            'diffida ad adempiere' => 6, '\bdiffida\b' => 4, 'messa in mora' => 5, 'intimazione di pagamento' => 4, 'sollecito di pagamento' => 3,
            'letzte mahnung' => 5, '\bmahnung\b' => 4, 'mise en demeure' => 5, 'formal notice' => 4, 'demand letter' => 4, 'final demand' => 4,
        ],
        'contract_termination' => [
            '\bdisdetta\b' => 5, 'recesso dal contratto' => 5, 'risoluzione del contratto' => 4, '\brecesso\b' => 2, 'k[üu]ndigung' => 5, 'r[ée]siliation' => 5,
            'termination of (?:the )?(?:contract|agreement)' => 5, 'notice of termination' => 5, 'cancellazione del contratto' => 3,
        ],
        'authority_data_request' => [
            'richiesta (?:di )?(?:dati|informazioni|documentazione|chiarimenti)' => 5, 'invito a comparire' => 4, 'questionario' => 3, 'guardia di finanza' => 3,
            'verifica fiscale' => 3, 'auskunftsbegehren' => 5, 'auskunftsersuchen' => 5, 'editionsverf[üu]gung' => 5, 'demande de renseignements' => 5,
            'request for information' => 5, 'information request' => 4, 'richiesta di documentazione' => 4,
        ],
        'public_tender_bando' => [
            'bando di gara' => 6, 'gara d.appalto' => 5, 'invito a presentare (?:l.)?offerta' => 5, 'procedura (?:negoziata|aperta|ristretta)' => 3, 'ausschreibung' => 5,
            '\bsubmission\b' => 3, 'appel d.offres' => 5, 'call for tenders?' => 5, 'request for proposals?' => 4, '\bcig\b' => 2, 'lettera d.invito' => 3,
        ],
    ];

    /**
     * Stop words of the four languages, used to detect the language of the text.
     *
     * @var array<string, list<string>>
     */
    private const array STOPWORDS = [
        'it' => ['il', 'lo', 'la', 'di', 'che', 'e', 'per', 'con', 'del', 'della', 'dei', 'non', 'una', 'sono', 'entro', 'giorni', 'ai', 'sensi', 'alla', 'dal'],
        'de' => ['der', 'die', 'das', 'und', 'ist', 'nicht', 'mit', 'von', 'zu', 'den', 'dem', 'des', 'ein', 'eine', 'innert', 'tagen', 'sie', 'wir', 'auf', 'für'],
        'fr' => ['le', 'la', 'les', 'de', 'des', 'du', 'et', 'est', 'pour', 'dans', 'une', 'un', 'que', 'qui', 'jours', 'délai', 'vous', 'nous', 'sur', 'au'],
        'en' => ['the', 'and', 'of', 'to', 'is', 'in', 'for', 'with', 'that', 'this', 'within', 'days', 'you', 'we', 'on', 'be', 'are', 'by', 'from', 'shall'],
    ];

    private const string CHE_UID = '/\bCHE[-\s]?(\d{3})\.?(\d{3})\.?(\d{3})(?:\s?(?:MWST|TVA|IVA))?\b/i';

    private const string CODICE_FISCALE = '/\b[A-Z]{6}\d{2}[A-EHLMPR-T]\d{2}[A-Z]\d{3}[A-Z]\b/i';

    private const string VAT_IT = '/(?:P\.?\s?IVA|partita\s+iva|VAT|MWST|TVA)\D{0,15}(?:IT)?\s?(\d{11})\b/i';

    /**
     * Words that start a clause that fixes a term, per language.
     */
    private const string TERM_TRIGGER = '/entro|termine|perentori|non oltre|dalla notifica|dal ricevimento|dalla ricezione|opposizione|ricorso|decorrenti|innert|innerhalb|binnen|frist|rechtsvorschlag|einsprache|beschwerde|nach zustellung|ab zustellung|dans les|dans un d[ée]lai|d[ée]lai|opposition|recours|d[èe]s la|[àa] compter|within|no later than|deadline|period of|from (?:the )?(?:date of )?(?:receipt|notification|service)/iu';

    private const string TERM_NUMBER = '/(\d{1,3})\s*(giorni|gg\.?|mesi|tagen|tage|monaten|monate|jours|mois|days|months)\b/iu';

    public function analyze(string $text, ?string $subject = null, ?Jurisdiction $hint = null): NlpAnalysis
    {
        $body = $this->normalize(trim(($subject !== null ? $subject."\n" : '').$text));
        $language = $this->detectLanguage($body);
        $jurisdiction = $this->detectJurisdiction($body, $language, $hint);
        [$category, $confidence, $matched] = $this->classify($body);
        [$amount, $currency] = $this->amount($body, $jurisdiction);
        $taxIds = $this->taxIds($body);
        $clauses = $this->clauses($body, $category, $jurisdiction);

        return new NlpAnalysis(
            $language, $jurisdiction, $category, $confidence, $this->authority($body), $taxIds[0] ?? null, $taxIds, $this->ibans($body),
            $this->caseReference($body), $amount, $currency, $this->summary($text), $clauses, $matched,
        );
    }

    /**
     * Lower-case text without invisible characters and repeated blanks; newlines are kept for the sentence heuristics.
     */
    private function normalize(string $text): string
    {
        $text = str_replace(["\u{00A0}", "\u{200B}", "\r"], [' ', '', ''], $text);

        return (string) preg_replace('/[ \t]+/u', ' ', $text);
    }

    private function detectLanguage(string $text): string
    {
        $tokens = preg_split('/[^\p{L}]+/u', mb_strtolower($text), -1, PREG_SPLIT_NO_EMPTY) ?: [];
        $counts = array_fill_keys(array_keys(self::STOPWORDS), 0);

        foreach ($tokens as $token) {
            foreach (self::STOPWORDS as $language => $words) {
                if (in_array($token, $words, true)) {
                    $counts[$language]++;
                }
            }
        }

        arsort($counts);
        $best = (string) array_key_first($counts);

        return $counts[$best] === 0 ? 'it' : $best;
    }

    private function detectJurisdiction(string $text, string $language, ?Jurisdiction $hint): Jurisdiction
    {
        $swiss = preg_match_all('/\bCHF\b|\bFr\.\s?\d|CHE[-\s]?\d{3}|schkg|betreibungsamt|zahlungsbefehl|office des poursuites|ufficio (?:di )?esecuzion|incamail|privasphere|kanton|canton|cantonal|rechtsvorschlag|\bLP\b|poursuite/iu', $text) ?: 0;
        $italian = preg_match_all('/\bEUR\b|€|agenzia delle entrate|codice fiscale|partita iva|\bp\.?\s?iva\b|c\.p\.c|d\.p\.r|d\.lgs|tribunale|\bpec\b|guardia di finanza|decreto ingiuntivo|cartella/iu', $text) ?: 0;

        if ($swiss !== $italian) {
            return $swiss > $italian ? Jurisdiction::Switzerland : Jurisdiction::Italy;
        }

        if ($hint !== null) {
            return $hint;
        }

        return in_array($language, ['de', 'fr'], true) ? Jurisdiction::Switzerland : Jurisdiction::Italy;
    }

    /**
     * @return array{0: ActCategory, 1: float, 2: list<string>}
     */
    private function classify(string $text): array
    {
        $scores = [];
        $matched = [];

        foreach (self::LEXICON as $category => $entries) {
            $scores[$category] = 0;

            foreach ($entries as $pattern => $weight) {
                if (preg_match('/'.$pattern.'/iu', $text, $hit) === 1) {
                    $scores[$category] += $weight;
                    $matched[$category][] = mb_strtolower($hit[0]);
                }
            }
        }

        arsort($scores);
        $best = (string) array_key_first($scores);
        $score = $scores[$best];

        if ($score < self::CategoryThreshold) {
            return [ActCategory::OrdinaryCertifiedComm, 0.5, []];
        }

        return [ActCategory::from($best), round($score / ($score + 2), 3), array_values(array_unique($matched[$best] ?? []))];
    }

    /**
     * The largest amount of the text: "EUR 12.450,00", "€ 1.234,50", "12.450,00 euro", "CHF 8'900.50", "Fr. 120.-", "8'900.50 CHF".
     *
     * @return array{0: ?string, 1: ?string}
     */
    private function amount(string $text, Jurisdiction $jurisdiction): array
    {
        $number = "(\d{1,3}(?:[.,'’ ]\d{3})+(?:[.,]\d{1,2})?|\d+(?:[.,]\d{1,2})?)(?:\.-)?";
        $found = [];

        $patterns = [
            '/\b(EUR|CHF|Fr\.|SFr\.?)\s?'.$number.'/iu' => [1, 2],
            '/(€)\s?'.$number.'/u' => [1, 2],
            '/'.$number.'\s?(EUR|CHF|euro|€|franchi|francs|Franken)/iu' => [2, 1],
        ];

        foreach ($patterns as $regex => [$currencyGroup, $numberGroup]) {
            if (preg_match_all($regex, $text, $matches, PREG_SET_ORDER) === false) {
                continue;
            }

            foreach ($matches as $match) {
                $value = $this->parseNumber($match[$numberGroup]);
                $currency = $this->currencyCode($match[$currencyGroup], $jurisdiction);

                if ($value !== null && $value > 0) {
                    $found[] = [$value, $currency];
                }
            }
        }

        if ($found === []) {
            return [null, null];
        }

        usort($found, static fn (array $a, array $b): int => $b[0] <=> $a[0]);

        return [number_format($found[0][0], 2, '.', ''), $found[0][1]];
    }

    private function currencyCode(string $token, Jurisdiction $jurisdiction): string
    {
        return match (mb_strtolower(trim($token, '. '))) {
            'chf', 'fr', 'sfr', 'franchi', 'francs', 'franken' => 'CHF',
            'eur', 'euro', '€' => 'EUR',
            default => $jurisdiction === Jurisdiction::Switzerland ? 'CHF' : 'EUR',
        };
    }

    /**
     * Parses European ("12.450,00"), Swiss ("8'900.50") and English ("1,234.50") number formats: the last separator followed by one or two digits is the decimal point.
     */
    private function parseNumber(string $raw): ?float
    {
        $raw = trim(str_replace(['’', "'", ' '], '', $raw));

        if (preg_match('/^(.*)[.,](\d{1,2})$/', $raw, $match) === 1 && ! preg_match('/^\d{1,3}[.,]\d{3}$/', $raw)) {
            $integer = (string) preg_replace('/[.,]/', '', $match[1]);

            return (float) ($integer.'.'.$match[2]);
        }

        $digits = (string) preg_replace('/[.,]/', '', $raw);

        return $digits === '' ? null : (float) $digits;
    }

    /**
     * @return list<string> normalized identifiers: CHE-123.456.789, IT01234567897, RSSMRA80A01H501U
     */
    private function taxIds(string $text): array
    {
        $ids = [];

        if (preg_match_all(self::CHE_UID, $text, $matches, PREG_SET_ORDER) !== false) {
            foreach ($matches as $match) {
                $ids[] = sprintf('CHE-%s.%s.%s', $match[1], $match[2], $match[3]);
            }
        }

        if (preg_match_all(self::VAT_IT, $text, $matches) !== false) {
            foreach ($matches[1] as $digits) {
                $ids[] = 'IT'.$digits;
            }
        }

        if (preg_match_all(self::CODICE_FISCALE, $text, $matches) !== false) {
            foreach ($matches[0] as $code) {
                $ids[] = strtoupper($code);
            }
        }

        return array_values(array_unique($ids));
    }

    /**
     * @return list<string>
     */
    private function ibans(string $text): array
    {
        if (preg_match_all('/\b([A-Z]{2}\d{2}(?:\s?[A-Z0-9]{4}){3,7}(?:\s?[A-Z0-9]{1,3})?)\b/', $text, $matches) === false) {
            return [];
        }

        $ibans = [];

        foreach ($matches[1] as $candidate) {
            $iban = (string) preg_replace('/\s+/', '', $candidate);

            if (strlen($iban) >= 15 && strlen($iban) <= 34 && in_array(substr($iban, 0, 2), ['IT', 'CH', 'LI', 'DE', 'FR', 'AT'], true)) {
                $ibans[] = $iban;
            }
        }

        return array_values(array_unique($ibans));
    }

    private function caseReference(string $text): ?string
    {
        $label = 'numero\s+(?:di\s+)?(?:pratica|protocollo|esecuzione|procedura|ruolo)|n\.?\s*pratica|pratica\s+n\.?|protocollo\s+n\.?|prot\.?|n\.?\s*atto|atto\s+n\.?|cartella(?:\s+di\s+pagamento)?\s+n\.?|avviso(?:\s+di\s+\w+)?\s+n\.?|r\.?g\.?\s+n\.?|'
            .'betreibung(?:s)?[-\s]?(?:nr|nummer)\.?|verfahrens?[-\s]?(?:nr|nummer)\.?|aktenzeichen|gesch[äa]ftsnummer|zeichen|'
            .'n[°o]\s*(?:de\s+)?(?:poursuite|dossier)|poursuite\s+n[°o]\.?|num[ée]ro\s+de\s+(?:poursuite|dossier)|case\s+(?:no\.?|number)|reference\s+(?:no\.?|number)|ref\.?';

        if (preg_match('/(?<!\p{L})(?:'.$label.')\s*[:.]?\s*((?=[A-Z0-9\/\-.]*\d)[A-Z0-9][A-Z0-9\/\-.]{2,30}(?: \d{3,})*)/iu', $text, $match) !== 1) {
            return null;
        }

        return rtrim($match[1], '.-/');
    }

    private function authority(string $text): ?string
    {
        $patterns = [
            'Agenzia delle Entrate[- ]Riscossione', 'Agenzia delle Entrate', 'Guardia di Finanza', 'INPS', 'INAIL',
            'Tribunale (?:ordinario |civile )?di [A-ZÀ-Ü][\p{L}\']+(?: [A-ZÀ-Ü][\p{L}\']+)?', 'Corte d\'Appello di [A-ZÀ-Ü][\p{L}\']+', 'Prefettura di [A-ZÀ-Ü][\p{L}\']+', 'Procura della Repubblica[^\n,.]{0,40}',
            'Ufficio (?:di )?Esecuzion[ei](?: e Fallimenti)?(?: (?:di|del distretto di) [A-ZÀ-Ü][\p{L}\']+)?', 'Betreibungsamt [A-ZÄÖÜ][\p{L}\- ]{2,30}', 'Office des poursuites (?:de |du |d\')?[A-ZÀ-Ü][\p{L}\- ]{2,30}',
            'Amministrazione cantonale delle contribuzioni', 'Steuerverwaltung(?: des Kantons)?(?: [A-ZÄÖÜ][\p{L}\-]+)?', 'Administration fiscale(?: cantonale)?(?: de [A-ZÀ-Ü][\p{L}\-]+)?',
            'Camera di Commercio(?: di [A-ZÀ-Ü][\p{L}\']+)?', 'Comune di [A-ZÀ-Ü][\p{L}\']+', 'Regione [A-ZÀ-Ü][\p{L}\']+', 'Amtsgericht [A-ZÄÖÜ][\p{L}\-]+', 'Bezirksgericht [A-ZÄÖÜ][\p{L}\-]+', 'Tribunal (?:de |du )?[A-ZÀ-Ü][\p{L}\- ]{2,30}',
        ];

        foreach ($patterns as $pattern) {
            if (preg_match('/'.$pattern.'/u', $text, $match) === 1) {
                return trim($match[0]);
            }
        }

        if (preg_match('/'.implode('|', $patterns).'/iu', $text, $match) === 1) {
            return trim($match[0]);
        }

        return null;
    }

    /**
     * The terms of the act: every "N days/months" figure inside a clause that fixes a term, or the statutory term of the kind of act.
     *
     * @return list<DeadlineClause>
     */
    private function clauses(string $text, ActCategory $category, Jurisdiction $jurisdiction): array
    {
        $clauses = [];
        $seen = [];

        if (preg_match_all(self::TERM_NUMBER, $text, $matches, PREG_SET_ORDER | PREG_OFFSET_CAPTURE) !== false) {
            foreach ($matches as $match) {
                $offset = (int) $match[0][1];
                $excerpt = $this->sentenceAround($text, $offset, strlen($match[0][0]));

                if (preg_match(self::TERM_TRIGGER, $excerpt) !== 1) {
                    continue;
                }

                $value = (int) $match[1][0];
                $unit = in_array(mb_strtolower($match[2][0]), ['mesi', 'monaten', 'monate', 'mois', 'months'], true) ? OffsetUnit::Months : OffsetUnit::Days;
                $key = $value.$unit->value;

                if ($value < 1 || isset($seen[$key])) {
                    continue;
                }

                $seen[$key] = true;
                $clauses[] = new DeadlineClause($excerpt, $value, $unit, 'explicit_clause', $jurisdiction);
            }
        }

        return $clauses !== [] ? $clauses : $this->statutoryDefault($text, $category, $jurisdiction);
    }

    /**
     * @return list<DeadlineClause>
     */
    private function statutoryDefault(string $text, ActCategory $category, Jurisdiction $jurisdiction): array
    {
        $excerpt = $this->firstSentence($text);
        $italian = $jurisdiction === Jurisdiction::Italy;

        return match ($category) {
            ActCategory::DebtEnforcementPrecetto => $italian
                ? [new DeadlineClause($excerpt, 10, OffsetUnit::Days, 'it_cpc_art480_precetto_10d', $jurisdiction, false, false)]
                : [new DeadlineClause($excerpt, 10, OffsetUnit::Days, 'ch_schkg_art74_rechtsvorschlag_10d', $jurisdiction, false, false)],
            ActCategory::ThirdPartyGarnishment => [new DeadlineClause($excerpt, null, OffsetUnit::Days, 'garnishment_immediate_effect', $jurisdiction, true, false)],
            ActCategory::TaxAssessmentCartella => $italian
                ? [new DeadlineClause($excerpt, 60, OffsetUnit::Days, 'it_dlgs546_art21_ricorso_60d', $jurisdiction, false, false)]
                : [new DeadlineClause($excerpt, 30, OffsetUnit::Days, 'ch_dbg_art132_einsprache_30d', $jurisdiction, false, false)],
            ActCategory::CourtSummonsDecree => $italian && preg_match('/decreto ingiuntivo/iu', $text) === 1
                ? [new DeadlineClause($excerpt, 40, OffsetUnit::Days, 'it_cpc_art641_opposizione_decreto_40d', $jurisdiction, false, false)]
                : [],
            ActCategory::FormalNoticeDiffida => $italian
                ? [new DeadlineClause($excerpt, 15, OffsetUnit::Days, 'it_cc_art1454_diffida_15d', $jurisdiction, false, false)]
                : [],
            default => [],
        };
    }

    /**
     * The sentence (or the line) that holds the match, capped to a readable excerpt.
     */
    private function sentenceAround(string $text, int $offset, int $length): string
    {
        $before = substr($text, 0, $offset);
        $newline = strrpos($before, "\n");
        $dot = strrpos($before, '. ');
        $start = max($newline === false ? 0 : $newline + 1, $dot === false ? 0 : $dot + 2);
        $after = substr($text, $offset + $length);
        $end = strcspn($after, "\n");
        $stop = strpos($after, '. ');
        $end = $stop === false ? $end : min($end, $stop + 1);
        $excerpt = trim(substr($text, $start, ($offset - $start) + $length + $end));

        return mb_strlen($excerpt) > 320 ? mb_substr($excerpt, 0, 317).'...' : $excerpt;
    }

    private function firstSentence(string $text): string
    {
        $clean = trim((string) preg_replace('/\s+/u', ' ', $text));

        return mb_strlen($clean) > 240 ? mb_substr($clean, 0, 237).'...' : $clean;
    }

    /**
     * Executive summary: the first two sentences of the body, free of greetings.
     */
    private function summary(string $text): string
    {
        $clean = trim((string) preg_replace('/\s+/u', ' ', $text));
        $clean = (string) preg_replace('/^(?:egregio|spett\.?le|gentile|sehr geehrte[r]?|madame|monsieur|dear)[^.]{0,80}[,:]\s*/iu', '', $clean);
        $sentences = preg_split('/(?<=[.!?])\s+/u', $clean, 3, PREG_SPLIT_NO_EMPTY) ?: [];
        $summary = trim(implode(' ', array_slice($sentences, 0, 2)));

        return mb_strlen($summary) > 400 ? mb_substr($summary, 0, 397).'...' : $summary;
    }
}
