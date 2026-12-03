<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;

/**
 * Parser of the GS1 UDI barcode of a medical device. Accepts the human readable form with parentheses "(01)GTIN(17)YYMMDD(10)LOT(21)SERIAL" and the raw
 * scanner form (keyboard wedge) where the variable length fields end with the GS character (ASCII 29) or "~"/"|" when the scanner maps it.
 * Application identifiers: 01 GTIN-14 (UDI-DI), 17 expiry YYMMDD, 10 lot, 21 serial number, 11 production date.
 */
final class UdiParser
{
    private const string GS = "\x1D";

    /** @var array<int|string, int|null> application identifier => fixed length (null = variable, up to 20); numeric identifiers become integer keys */
    private const array IDENTIFIERS = ['01' => 14, '11' => 6, '17' => 6, '10' => null, '21' => null];

    /**
     * @return array{gtin: string, lot: string|null, serial: string|null, expiry: string|null, production_date: string|null}
     *
     * @throws ClinicException udi_invalid, udi_gtin_checksum
     */
    public function parse(string $barcode): array
    {
        $raw = trim($barcode);

        if ($raw === '') {
            throw ClinicException::because('udi_invalid');
        }

        $fields = str_contains($raw, '(') ? $this->parseBracketed($raw) : $this->parseRaw($raw);

        if (! isset($fields['01']) || ! ctype_digit($fields['01']) || strlen($fields['01']) !== 14) {
            throw ClinicException::because('udi_invalid');
        }

        if (! $this->validGtin($fields['01'])) {
            throw ClinicException::because('udi_gtin_checksum');
        }

        return [
            'gtin' => $fields['01'],
            'lot' => $fields['10'] ?? null,
            'serial' => $fields['21'] ?? null,
            'expiry' => isset($fields['17']) ? $this->date($fields['17']) : null,
            'production_date' => isset($fields['11']) ? $this->date($fields['11']) : null,
        ];
    }

    /**
     * GS1 check digit of a GTIN-14 (mod 10, weights 3 and 1 from the right).
     */
    public function validGtin(string $gtin): bool
    {
        if (! ctype_digit($gtin) || strlen($gtin) !== 14) {
            return false;
        }

        $sum = 0;

        for ($i = 0; $i < 13; $i++) {
            $sum += (int) $gtin[$i] * ($i % 2 === 0 ? 3 : 1);
        }

        return ((10 - $sum % 10) % 10) === (int) $gtin[13];
    }

    /**
     * @return array<int|string, string>
     */
    private function parseBracketed(string $raw): array
    {
        if (preg_match_all('/\((\d{2})\)([^(]+)/', $raw, $matches, PREG_SET_ORDER) === 0) {
            throw ClinicException::because('udi_invalid');
        }

        $fields = [];

        foreach ($matches as $match) {
            if (array_key_exists($match[1], self::IDENTIFIERS)) {
                $fields[$match[1]] = trim($match[2]);
            }
        }

        return $fields;
    }

    /**
     * @return array<int|string, string>
     */
    private function parseRaw(string $raw): array
    {
        $raw = str_replace(['~', '|', '<GS>'], self::GS, $raw);
        $fields = [];
        $position = 0;
        $length = strlen($raw);

        while ($position < $length) {
            if ($raw[$position] === self::GS) {
                $position++;

                continue;
            }

            $identifier = substr($raw, $position, 2);

            if (! array_key_exists($identifier, self::IDENTIFIERS)) {
                throw ClinicException::because('udi_invalid');
            }

            $position += 2;
            $fixed = self::IDENTIFIERS[$identifier];

            if ($fixed !== null) {
                $value = substr($raw, $position, $fixed);

                if (strlen($value) !== $fixed) {
                    throw ClinicException::because('udi_invalid');
                }

                $position += $fixed;
            } else {
                $end = strpos($raw, self::GS, $position);
                $end = $end === false ? $length : $end;
                $value = substr($raw, $position, min($end - $position, 20));
                $position += strlen($value);
            }

            $fields[$identifier] = $value;
        }

        return $fields;
    }

    /**
     * YYMMDD to an ISO date; a day of 00 means the last day of the month (GS1 rule).
     */
    private function date(string $value): string
    {
        if (! ctype_digit($value) || strlen($value) !== 6) {
            throw ClinicException::because('udi_invalid');
        }

        $year = 2000 + (int) substr($value, 0, 2);
        $month = (int) substr($value, 2, 2);
        $day = (int) substr($value, 4, 2);

        if ($month < 1 || $month > 12) {
            throw ClinicException::because('udi_invalid');
        }

        if ($day === 0) {
            $day = (int) date('t', (int) mktime(0, 0, 0, $month, 1, $year));
        }

        if (! checkdate($month, $day, $year)) {
            throw ClinicException::because('udi_invalid');
        }

        return sprintf('%04d-%02d-%02d', $year, $month, $day);
    }
}
