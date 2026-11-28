<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Services;

use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;

/**
 * GS1 identifiers of the frames: EAN-13 / GTIN-13 with the check digit, the GTIN-14 of the UDI Device Identifier and the GS1-128
 * application identifier string of the UDI label ((01) GTIN, (11) production date, (10) lot, (21) serial).
 */
final class Gs1Codes
{
    public function checkDigit(string $digits): int
    {
        $sum = 0;
        $reversed = strrev($digits);

        for ($i = 0, $length = strlen($reversed); $i < $length; $i++) {
            $sum += (int) $reversed[$i] * ($i % 2 === 0 ? 3 : 1);
        }

        return (10 - ($sum % 10)) % 10;
    }

    /**
     * The EAN-13 of an item: the company prefix, the item reference left padded with zeros and the check digit.
     *
     * @throws EyewearException gs1_prefix_invalid, gs1_reference_overflow
     */
    public function ean13(string $companyPrefix, int $itemReference): string
    {
        if (preg_match('/^\d{7,9}$/', $companyPrefix) !== 1) {
            throw EyewearException::because('gs1_prefix_invalid');
        }

        $width = 12 - strlen($companyPrefix);

        if ($itemReference < 0 || strlen((string) $itemReference) > $width) {
            throw EyewearException::because('gs1_reference_overflow', ['width' => $width]);
        }

        $base = $companyPrefix.str_pad((string) $itemReference, $width, '0', STR_PAD_LEFT);

        return $base.$this->checkDigit($base);
    }

    public function isValidEan13(string $code): bool
    {
        return preg_match('/^\d{13}$/', $code) === 1 && $this->checkDigit(substr($code, 0, 12)) === (int) $code[12];
    }

    /** GTIN-14 of the Device Identifier: indicator digit 0 followed by the EAN-13 (same check digit). */
    public function gtin14(string $ean13): string
    {
        return '0'.$ean13;
    }

    /**
     * GS1-128 element string of the UDI label.
     *
     * @return array{human_readable: string, data: string}
     */
    public function udiLabel(string $gtin14, ?string $lot = null, ?string $productionDate = null, ?string $serial = null): array
    {
        $parts = [['01', $gtin14]];

        if ($productionDate !== null && preg_match('/^\d{4}-\d{2}-\d{2}$/', $productionDate) === 1) {
            $parts[] = ['11', substr($productionDate, 2, 2).substr($productionDate, 5, 2).substr($productionDate, 8, 2)];
        }

        if ($lot !== null && $lot !== '') {
            $parts[] = ['10', $lot];
        }

        if ($serial !== null && $serial !== '') {
            $parts[] = ['21', $serial];
        }

        return [
            'human_readable' => implode('', array_map(static fn (array $part): string => '('.$part[0].')'.$part[1], $parts)),
            'data' => implode('', array_map(static fn (array $part): string => $part[0].$part[1], $parts)),
        ];
    }

    /** Hang tag ("coda di topo") Code 128 string. */
    public function hangTag(string $prefix, int $sequence): string
    {
        return $prefix.str_pad((string) $sequence, 8, '0', STR_PAD_LEFT);
    }
}
