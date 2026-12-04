<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

use DOMDocument;
use DOMElement;
use DOMNode;
use DOMXPath;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;

/**
 * Reads the nodes of an inbound FatturaPA XML that carry the subsidy references: the CUP (CodiceCUP in DatiOrdineAcquisto, DatiContratto,
 * DatiConvenzione, DatiRicezione), the Causale of DatiGeneraliDocumento and the AltriDatiGestionali / Descrizione of the lines. The statutory clause is
 * found when the normalised expected wording is contained in one of the texts, or when every statutory reference of the wording (Art. 38 D.L. 19/2024,
 * L. 178/2020, L. 160/2019, Nuova Sabatini, ...) appears in the invoice (tolerates reordered or abbreviated wording).
 */
final class FatturaPaInspector
{
    private const array CUP_PARENTS = ['DatiOrdineAcquisto', 'DatiContratto', 'DatiConvenzione', 'DatiRicezione', 'DatiFattureCollegate'];

    /**
     * @return array{invoice_number: ?string, supplier_name: ?string, cup_found: bool, clause_found: bool, matched_fields: list<array{field: string, value: string, matched: bool}>, snippet: string, references_found: list<string>, references_expected: list<string>}
     */
    public function inspect(string $xml, ?string $expectedCup, ?string $expectedClause): array
    {
        $document = $this->load($xml);
        $xpath = new DOMXPath($document);

        $matched = [];
        $cupHit = false;

        foreach ($xpath->query("//*[local-name()='CodiceCUP']") ?: [] as $node) {
            $parent = $node->parentNode->localName ?? '';
            $value = trim((string) $node->textContent);
            $hit = $expectedCup !== null && $this->normalizeCup($value) === $this->normalizeCup($expectedCup);
            $cupHit = $cupHit || $hit;
            $matched[] = ['field' => (in_array($parent, self::CUP_PARENTS, true) ? $parent : 'DatiGenerali').'/CodiceCUP', 'value' => $value, 'matched' => $hit];
        }

        $texts = [];

        foreach ($xpath->query("//*[local-name()='DatiGeneraliDocumento']/*[local-name()='Causale']") ?: [] as $node) {
            $texts[] = ['field' => 'DatiGeneraliDocumento/Causale', 'value' => trim((string) $node->textContent)];
        }

        foreach ($xpath->query("//*[local-name()='DettaglioLinee']/*[local-name()='AltriDatiGestionali']") ?: [] as $node) {
            $texts[] = ['field' => 'DettaglioLinee/AltriDatiGestionali', 'value' => trim(implode(' ', array_filter([
                $this->childText($node, 'TipoDato'), $this->childText($node, 'RiferimentoTesto'), $this->childText($node, 'RiferimentoNumero'), $this->childText($node, 'RiferimentoData'),
            ])))];
        }

        foreach ($xpath->query("//*[local-name()='DettaglioLinee']/*[local-name()='Descrizione']") ?: [] as $node) {
            $texts[] = ['field' => 'DettaglioLinee/Descrizione', 'value' => trim((string) $node->textContent)];
        }

        $expectedReferences = $expectedClause === null ? [] : $this->references($expectedClause);
        $foundReferences = [];
        $clauseHit = $expectedClause === null || trim($expectedClause) === '';
        $normalizedExpected = $expectedClause === null ? '' : $this->normalize($expectedClause);
        $allNormalized = '';

        foreach ($texts as $text) {
            $normalized = $this->normalize($text['value']);
            $allNormalized .= ' '.$normalized;
            $hit = $normalizedExpected !== '' && str_contains($normalized, $normalizedExpected);
            $clauseHit = $clauseHit || $hit;
            $matched[] = ['field' => $text['field'], 'value' => $text['value'], 'matched' => $hit];
        }

        foreach ($expectedReferences as $reference) {
            if (str_contains($allNormalized, $reference)) {
                $foundReferences[] = $reference;
            }
        }

        // Fuzzy: every statutory reference of the wording is present somewhere in the invoice.
        if (! $clauseHit && $expectedReferences !== [] && count($foundReferences) === count($expectedReferences)) {
            $clauseHit = true;
        }

        return [
            'invoice_number' => $this->first($xpath, "//*[local-name()='DatiGeneraliDocumento']/*[local-name()='Numero']"),
            'supplier_name' => $this->first($xpath, "//*[local-name()='CedentePrestatore']//*[local-name()='Denominazione']")
                ?? trim(implode(' ', array_filter([
                    $this->first($xpath, "//*[local-name()='CedentePrestatore']//*[local-name()='Nome']"),
                    $this->first($xpath, "//*[local-name()='CedentePrestatore']//*[local-name()='Cognome']"),
                ]))) ?: null,
            'cup_found' => $expectedCup === null || trim($expectedCup) === '' ? true : $cupHit,
            'clause_found' => $clauseHit,
            'matched_fields' => $matched,
            'snippet' => $this->snippet($document, $xpath),
            'references_found' => $foundReferences,
            'references_expected' => $expectedReferences,
        ];
    }

    /**
     * Lower case, no accents, dots and commas dropped, every other separator a single space, filler words dropped ("Art. 38 del D.L. n. 19/2024" and
     * "dell'art. 38 D.L. 19/2024" both become "art 38 dl 19 2024"; "Legge 178/2020" becomes "l 178 2020").
     */
    public function normalize(string $text): string
    {
        $text = mb_strtolower($text, 'UTF-8');
        $text = strtr($text, ['à' => 'a', 'è' => 'e', 'é' => 'e', 'ì' => 'i', 'ò' => 'o', 'ù' => 'u', 'ä' => 'a', 'ö' => 'o', 'ü' => 'u', 'ê' => 'e', 'ç' => 'c', '°' => ' ']);
        $text = str_replace(['.', ','], '', $text);
        $text = (string) preg_replace('/[^a-z0-9]+/', ' ', $text);
        $text = (string) preg_replace('/\bdecreto legge\b/', 'dl', $text);
        $text = (string) preg_replace('/\blegge\b/', 'l', $text);
        $text = (string) preg_replace('/\b(?:ai|sensi|del|dello|della|dell|dei|degli|di|n|nr|no|numero)\b/', ' ', $text);

        return trim((string) preg_replace('/\s+/', ' ', $text));
    }

    /**
     * Statutory references of a wording, normalised: the article, the decree-law, the law, the legislative decree and the Nuova Sabatini, each on its own
     * so a reordered wording still carries all of them.
     *
     * @return list<string>
     */
    public function references(string $clause): array
    {
        $normalized = $this->normalize($clause);
        $found = [];

        foreach ([
            '/\bart \d+(?: bis| ter| quater)?\b/',
            '/\bdl \d+ \d{4}\b/',
            '/\bl \d+ \d{4}\b/',
            '/\bdlgs \d+ \d{4}\b/',
            '/\bnuova sabatini\b/',
        ] as $pattern) {
            if (preg_match_all($pattern, $normalized, $matches) > 0) {
                array_push($found, ...$matches[0]);
            }
        }

        return array_values(array_unique($found));
    }

    private function normalizeCup(string $cup): string
    {
        return strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', $cup));
    }

    private function load(string $xml): DOMDocument
    {
        $xml = trim($xml);

        if ($xml === '') {
            throw GrantsDomainException::because('invoice_xml_invalid');
        }

        $previous = libxml_use_internal_errors(true);
        $document = new DOMDocument;
        $loaded = $document->loadXML($xml, LIBXML_NONET | LIBXML_NOBLANKS);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if (! $loaded) {
            throw GrantsDomainException::because('invoice_xml_invalid');
        }

        return $document;
    }

    private function first(DOMXPath $xpath, string $query): ?string
    {
        $nodes = $xpath->query($query);
        $node = $nodes === false ? null : $nodes->item(0);

        return $node === null ? null : (trim($node->textContent) ?: null);
    }

    private function childText(DOMNode $node, string $name): ?string
    {
        foreach ($node->childNodes as $child) {
            if ($child instanceof DOMElement && $child->localName === $name) {
                return trim($child->textContent) ?: null;
            }
        }

        return null;
    }

    /** The reference carrying nodes only, for the inspector preview (never the whole invoice). */
    private function snippet(DOMDocument $document, DOMXPath $xpath): string
    {
        $parts = [];

        foreach ($xpath->query("//*[local-name()='CodiceCUP' or local-name()='Causale' or local-name()='AltriDatiGestionali']") ?: [] as $node) {
            $parts[] = (string) $document->saveXML($node);
        }

        return mb_substr(implode("\n", $parts), 0, 4000);
    }
}
