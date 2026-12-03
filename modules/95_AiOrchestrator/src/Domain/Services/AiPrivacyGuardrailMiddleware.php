<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Services;

use Modules\AiOrchestrator\Domain\Contracts\IAiPrivacyGuardrailMiddleware;

/**
 * Deterministic detection of the personal and financial identifiers of Swiss and Italian business text, and their reversible
 * replacement by placeholders:
 *
 *  - IBAN (country length and mod 97 check; CH, LI, IT and every other ISO country), e-mail address;
 *  - AHV / AVS number 756.xxxx.xxxx.xx (EAN-13 check digit);
 *  - UID / IDE CHE-xxx.xxx.xxx with the optional MWST / TVA / IVA suffix;
 *  - Italian Partita IVA (IT + 11 digits always; 11 bare digits only with a valid check digit) and Codice Fiscale (16 characters with
 *    the omocodia substitutions, or 11 digits next to the words "codice fiscale" / "C.F.");
 *  - Swiss and Italian phone numbers (+41, +39, 0041, 0039 and the national formats);
 *  - the names and addresses the calling module passes as entities.
 *
 * The order of the steps matters: what is already a placeholder is never matched again by a later step.
 */
final class AiPrivacyGuardrailMiddleware implements IAiPrivacyGuardrailMiddleware
{
    /** Length of the IBAN by country; a country that is missing is accepted from 15 to 34 characters when the check holds. */
    private const array IBAN_LENGTHS = [
        'CH' => 21, 'LI' => 21, 'IT' => 27, 'DE' => 22, 'FR' => 27, 'AT' => 20, 'ES' => 24, 'GB' => 22, 'NL' => 18, 'BE' => 16, 'LU' => 20,
        'PT' => 25, 'IE' => 22, 'SM' => 27, 'MC' => 27, 'DK' => 18, 'SE' => 24, 'NO' => 15, 'FI' => 18, 'PL' => 28, 'CZ' => 24, 'GR' => 27,
    ];

    private const array ENTITY_TYPES = ['PERSON', 'COMPANY', 'ADDRESS'];

    public function redact(string $text, PiiRedactionVault $vault, array $entities = []): string
    {
        if (trim($text) === '') {
            return $text;
        }

        $text = $this->redactEntities($text, $vault, $entities);
        $text = $this->redactIbans($text, $vault);
        $text = $this->redactEmails($text, $vault);
        $text = $this->redactAhv($text, $vault);
        $text = $this->redactUid($text, $vault);
        $text = $this->redactPrefixedVat($text, $vault);
        $text = $this->redactCodiceFiscale($text, $vault);
        $text = $this->redactBareElevenDigits($text, $vault);

        return $this->redactPhones($text, $vault);
    }

    public function rehydrate(string $text, PiiRedactionVault $vault): string
    {
        if ($vault->isEmpty()) {
            return $text;
        }

        // The model may change the case of a placeholder ("[person_01]"); the vault looks it up in upper case.
        return (string) preg_replace_callback(
            '/\[([A-Za-z]+(?:_[A-Za-z]+)*_\d{2,})\]/',
            static fn (array $match): string => $vault->original('['.$match[1].']') ?? $match[0],
            $text,
        );
    }

    /**
     * @param  list<array{type: string, value: string}>  $entities
     */
    private function redactEntities(string $text, PiiRedactionVault $vault, array $entities): string
    {
        $clean = [];

        foreach ($entities as $entity) {
            $value = trim($entity['value']);
            $type = strtoupper($entity['type']);

            if ($value !== '' && in_array($type, self::ENTITY_TYPES, true)) {
                $clean[$value] = $type;
            }
        }

        // Longest first: "Rossi Meccanica SA" before "Rossi".
        uksort($clean, static fn (string $a, string $b): int => mb_strlen($b) <=> mb_strlen($a));

        foreach ($clean as $value => $type) {
            $text = (string) preg_replace_callback(
                '/(?<![\p{L}\p{N}])'.preg_quote((string) $value, '/').'(?![\p{L}\p{N}])/iu',
                static fn (array $match): string => $vault->tokenFor($type, $match[0]),
                $text,
            );
        }

        return $text;
    }

    private function redactIbans(string $text, PiiRedactionVault $vault): string
    {
        // A candidate may swallow the words after the IBAN ("CH93 0076 ... 7 e IT60 X054 ..."): only the characters of the IBAN are replaced
        // and the scan goes on right after them, so a second IBAN in the same sentence is found too.
        $pattern = '/\b[A-Z]{2}\d{2}(?:[ ]?[A-Z0-9]{1,4}){3,12}\b/i';
        $result = '';
        $offset = 0;

        while (preg_match($pattern, $text, $match, PREG_OFFSET_CAPTURE, $offset) === 1) {
            [$raw, $start] = $match[0];
            $result .= substr($text, $offset, $start - $offset);
            $length = $this->ibanLength($raw);

            if ($length === null) {
                $result .= $raw[0];
                $offset = $start + 1;

                continue;
            }

            $result .= $vault->tokenFor('IBAN', substr($raw, 0, $length));
            $offset = $start + $length;
        }

        return $result.substr($text, $offset);
    }

    /**
     * Number of bytes of the candidate that form a valid IBAN (spaces included), or null when it does not start with one.
     */
    private function ibanLength(string $raw): ?int
    {
        $expected = self::IBAN_LENGTHS[strtoupper(substr($raw, 0, 2))] ?? null;
        $compact = '';
        $end = null;

        for ($i = 0, $length = strlen($raw); $i < $length; $i++) {
            if ($raw[$i] === ' ') {
                continue;
            }

            $compact .= $raw[$i];

            if ($expected !== null && strlen($compact) === $expected) {
                $end = $i + 1;
                break;
            }
        }

        if ($expected === null) {
            if (strlen($compact) < 15 || strlen($compact) > 34) {
                return null;
            }

            $end = strlen($raw);
        }

        return $end !== null && $this->ibanChecksumHolds($compact) ? $end : null;
    }

    private function ibanChecksumHolds(string $iban): bool
    {
        $rearranged = strtoupper(substr($iban, 4).substr($iban, 0, 4));
        $remainder = 0;

        foreach (str_split($rearranged) as $character) {
            $value = ctype_digit($character) ? (int) $character : ord($character) - 55;

            if ($value < 0 || $value > 35) {
                return false;
            }

            $remainder = (int) (($remainder.(string) $value) % 97);
        }

        return $remainder === 1;
    }

    private function redactEmails(string $text, PiiRedactionVault $vault): string
    {
        return (string) preg_replace_callback(
            '/[A-Z0-9._%+\-]+@[A-Z0-9\-]+(?:\.[A-Z0-9\-]+)*\.[A-Z]{2,}/i',
            static fn (array $match): string => $vault->tokenFor('EMAIL', $match[0]),
            $text,
        );
    }

    private function redactAhv(string $text, PiiRedactionVault $vault): string
    {
        return (string) preg_replace_callback('/(?<!\d)756[.\s]?\d{4}[.\s]?\d{4}[.\s]?\d{2}(?!\d)/', function (array $match) use ($vault): string {
            $digits = (string) preg_replace('/\D/', '', $match[0]);

            return $this->ean13ChecksumHolds($digits) ? $vault->tokenFor('AHV', $match[0]) : $match[0];
        }, $text);
    }

    private function ean13ChecksumHolds(string $digits): bool
    {
        if (strlen($digits) !== 13) {
            return false;
        }

        $sum = 0;

        for ($i = 0; $i < 12; $i++) {
            $sum += ((int) $digits[$i]) * ($i % 2 === 0 ? 1 : 3);
        }

        return ((10 - $sum % 10) % 10) === (int) $digits[12];
    }

    private function redactUid(string $text, PiiRedactionVault $vault): string
    {
        return (string) preg_replace_callback(
            '/\bCHE[-\s]?\d{3}[.\s]?\d{3}[.\s]?\d{3}(?:\s?(?:MWST|TVA|IVA))?\b/i',
            static fn (array $match): string => $vault->tokenFor('UID_CH', $match[0]),
            $text,
        );
    }

    private function redactPrefixedVat(string $text, PiiRedactionVault $vault): string
    {
        // Redacted without the check digit: leaking a mistyped VAT number is worse than hiding a harmless one.
        return (string) preg_replace_callback(
            '/\bIT\s?\d{11}\b/i',
            static fn (array $match): string => $vault->tokenFor('PIVA', $match[0]),
            $text,
        );
    }

    private function redactCodiceFiscale(string $text, PiiRedactionVault $vault): string
    {
        return (string) preg_replace_callback(
            '/\b[A-Z]{6}[0-9LMNP-V]{2}[A-EHLMPR-T][0-9LMNP-V]{2}[A-Z][0-9LMNP-V]{3}[A-Z]\b/i',
            static fn (array $match): string => $vault->tokenFor('CF', $match[0]),
            $text,
        );
    }

    /**
     * Eleven bare digits: a Codice Fiscale of an entity when the words "codice fiscale" / "C.F." stand just before, a Partita IVA when
     * the check digit holds, anything else (an order number, a timestamp) is left alone.
     */
    private function redactBareElevenDigits(string $text, PiiRedactionVault $vault): string
    {
        if (preg_match_all('/(?<![\d.])\d{11}(?!\d)/', $text, $matches, PREG_OFFSET_CAPTURE) === 0) {
            return $text;
        }

        $result = '';
        $cursor = 0;

        foreach ($matches[0] as [$number, $offset]) {
            $before = substr($text, max(0, $offset - 30), min(30, $offset));
            $isFiscalCodeOfEntity = preg_match('/(?:c\.?\s?f\.?|codice\s+fiscale|cod\.?\s+fisc\.?)\W*$/i', $before) === 1;

            $result .= substr($text, $cursor, $offset - $cursor);
            $cursor = $offset + strlen($number);

            if ($isFiscalCodeOfEntity) {
                $result .= $vault->tokenFor('CF', $number);
            } elseif ($this->italianVatChecksumHolds($number)) {
                $result .= $vault->tokenFor('PIVA', $number);
            } else {
                $result .= $number;
            }
        }

        return $result.substr($text, $cursor);
    }

    private function italianVatChecksumHolds(string $digits): bool
    {
        $sum = 0;

        for ($i = 0; $i < 11; $i++) {
            $digit = (int) $digits[$i];

            if ($i % 2 === 1) {
                $digit *= 2;
                $digit = $digit > 9 ? $digit - 9 : $digit;
            }

            $sum += $digit;
        }

        return $sum % 10 === 0;
    }

    private function redactPhones(string $text, PiiRedactionVault $vault): string
    {
        $patterns = [
            // +41 / 0041 / +39 / 0039, with an optional (0) trunk digit and any separators.
            '/(?<![\w+])(?:\+|00)(?:41|39)(?:[\s.\-]?\(0\))?(?:[\s.\-]?\d){8,11}(?!\d)/',
            // Swiss national: 0xx xxx xx xx.
            '/(?<![\d+])0[1-9]\d(?:[\s.]?\d){7}(?!\d)/',
            // Italian mobile 3xx xxxxxxx and landline 0xx xxxxxxx.
            '/(?<![\d+])(?:3\d{2}(?:[\s.\-]?\d){6,7}|0\d{1,3}[\s.\-]?\d{5,8})(?!\d)/',
        ];

        foreach ($patterns as $pattern) {
            $text = (string) preg_replace_callback(
                $pattern,
                static fn (array $match): string => $vault->tokenFor('PHONE', $match[0]),
                $text,
            );
        }

        return $text;
    }
}
