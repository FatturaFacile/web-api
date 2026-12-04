<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Gs1;

use Carbon\CarbonImmutable;
use Modules\Wms\Picking\Support\Gs1;

/**
 * Splits a GS1 element string into its application identifiers. Handles the human readable form "(01)0950...(10)LOT", the
 * data carrier form with FNC1 / ASCII 29 group separators (GS1-128, GS1 DataMatrix, GS1 QR) and a bare string whose
 * fixed-length AIs run into each other. Dates are normalised to ISO (day 00 means the last day of the month), measures to a
 * decimal string, and check digits of GTIN / SSCC are verified.
 *
 * Each element is {ai, key, kind, raw, value, unit, valid, error}.
 */
final class Gs1Parser
{
    /**
     * @return array{elements: list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>, errors: list<string>}
     */
    public function parse(string $text): array
    {
        $text = ltrim($text, Gs1Catalog::GROUP_SEPARATOR);

        return str_contains($text, '(') ? $this->parseBracketed($text) : $this->parseElementString($text);
    }

    /**
     * Whether the text can be read as a clean GS1 element string: at least one AI, no unknown AI and no malformed value.
     */
    public function isElementString(string $text): bool
    {
        $result = $this->parse($text);

        return $result['elements'] !== [] && $result['errors'] === [];
    }

    /**
     * The Italian pharmaceutical code (AIC) a GTIN element names: a valid GTIN-14 "0380" + AIC + check digit, or null for any
     * other GTIN. A DataMatrix of a medicine pack carries it as AI 01.
     *
     * @param  list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>  $elements
     */
    public function pharmaAic(array $elements): ?string
    {
        foreach ($elements as $element) {
            if ($element['valid'] && $element['ai'] === '01' && ($aic = AicCode::fromGtin($element['value'])) !== null) {
                return $aic;
            }
        }

        return null;
    }

    /**
     * @return array{elements: list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>, errors: list<string>}
     */
    private function parseBracketed(string $text): array
    {
        $elements = [];
        $errors = [];

        if (preg_match_all('/\((\d{2,4})\)([^(]*)/', $text, $matches, PREG_SET_ORDER) === 0) {
            return ['elements' => [], 'errors' => ['malformed']];
        }

        foreach ($matches as $match) {
            $definition = Gs1Catalog::find($match[1]);
            $raw = rtrim($match[2], Gs1Catalog::GROUP_SEPARATOR);

            if ($definition === null) {
                $errors[] = 'unknown_ai:'.$match[1];

                continue;
            }

            $elements[] = $this->element($match[1], $definition, $raw);
        }

        return ['elements' => $elements, 'errors' => array_merge($errors, $this->elementErrors($elements))];
    }

    /**
     * @return array{elements: list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>, errors: list<string>}
     */
    private function parseElementString(string $text): array
    {
        $elements = [];
        $errors = [];
        $rest = $text;

        while ($rest !== '') {
            $ai = Gs1Catalog::matchPrefix($rest);

            if ($ai === null) {
                $errors[] = 'unknown_ai:'.substr($rest, 0, 2);

                break;
            }

            $definition = Gs1Catalog::find($ai);
            $rest = substr($rest, strlen($ai));

            if ($definition === null) {
                break;
            }

            if ($definition['length'] !== null) {
                $raw = substr($rest, 0, $definition['length']);
                $rest = substr($rest, $definition['length']);
            } else {
                $end = strpos($rest, Gs1Catalog::GROUP_SEPARATOR);
                $raw = $end === false ? $rest : substr($rest, 0, $end);
                $rest = $end === false ? '' : substr($rest, $end + 1);
            }

            $elements[] = $this->element($ai, $definition, $raw);
            $rest = ltrim($rest, Gs1Catalog::GROUP_SEPARATOR);
        }

        return ['elements' => $elements, 'errors' => array_merge($errors, $this->elementErrors($elements))];
    }

    /**
     * @param  array{kind: string, length: ?int, max: int, key: string, unit: ?string}  $definition
     * @return array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}
     */
    private function element(string $ai, array $definition, string $raw): array
    {
        $error = $this->validate($ai, $definition, $raw);
        $value = $raw;

        if ($error === null) {
            $value = match ($definition['kind']) {
                'date' => $this->isoDate($raw) ?? $raw,
                'measure' => $this->measure($ai, $raw),
                default => $raw,
            };
        }

        return [
            'ai' => $ai,
            'key' => $definition['key'],
            'kind' => $definition['kind'],
            'raw' => $raw,
            'value' => $value,
            'unit' => $definition['unit'],
            'valid' => $error === null,
            'error' => $error,
        ];
    }

    /**
     * @param  array{kind: string, length: ?int, max: int, key: string, unit: ?string}  $definition
     */
    private function validate(string $ai, array $definition, string $raw): ?string
    {
        if ($raw === '') {
            return 'empty';
        }

        if ($definition['length'] !== null && strlen($raw) !== $definition['length']) {
            return 'length';
        }

        if (strlen($raw) > $definition['max']) {
            return 'length';
        }

        if (in_array($definition['kind'], ['numeric', 'date', 'measure'], true) && ! ctype_digit($raw)) {
            return 'format';
        }

        if ($definition['kind'] === 'alnum' && preg_match('/^[\x21-\x22\x25-\x2F\x30-\x39\x3A-\x3F\x41-\x5A\x5F\x61-\x7A]+$/', $raw) !== 1) {
            return 'format';
        }

        if ($definition['kind'] === 'date' && $this->isoDate($raw) === null) {
            return 'date';
        }

        if (in_array($ai, ['00', '01', '02'], true) && Gs1::checkDigit(substr($raw, 0, -1)) !== (int) substr($raw, -1)) {
            return 'check_digit';
        }

        return null;
    }

    /**
     * YYMMDD to YYYY-MM-DD. Day 00 is the last day of the month; the century follows the GS1 rule (a year more than 50 years
     * ahead belongs to the previous century).
     */
    public function isoDate(string $yymmdd): ?string
    {
        if (preg_match('/^(\d{2})(\d{2})(\d{2})$/', $yymmdd, $parts) !== 1) {
            return null;
        }

        $currentYear = (int) CarbonImmutable::now()->format('Y');
        $year = intdiv($currentYear, 100) * 100 + (int) $parts[1];

        if ($year - $currentYear > 50) {
            $year -= 100;
        } elseif ($currentYear - $year >= 50) {
            $year += 100;
        }

        $month = (int) $parts[2];
        $day = (int) $parts[3];

        if ($month < 1 || $month > 12) {
            return null;
        }

        if ($day === 0) {
            $day = (int) date('t', (int) mktime(0, 0, 0, $month, 1, $year));
        }

        return checkdate($month, $day, $year) ? sprintf('%04d-%02d-%02d', $year, $month, $day) : null;
    }

    /**
     * The six digits of a measure AI with the decimal point `n` places from the right: "3103" + "000750" is 0.750.
     */
    private function measure(string $ai, string $raw): string
    {
        $decimals = Gs1Catalog::decimals($ai);

        if ($decimals === 0) {
            return (string) (int) $raw;
        }

        $padded = str_pad($raw, $decimals + 1, '0', STR_PAD_LEFT);

        return (string) (int) substr($padded, 0, -$decimals).'.'.substr($padded, -$decimals);
    }

    /**
     * @param  list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>  $elements
     * @return list<string>
     */
    private function elementErrors(array $elements): array
    {
        $errors = [];

        foreach ($elements as $element) {
            if (! $element['valid']) {
                $errors[] = $element['error'].':'.$element['ai'];
            }
        }

        return $errors;
    }
}
