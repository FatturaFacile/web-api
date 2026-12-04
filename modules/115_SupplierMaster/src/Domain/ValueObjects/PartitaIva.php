<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\ValueObjects;

/**
 * Italian VAT number (partita IVA): 11 digits, the last one is a Luhn-style check digit; the Italian prefix IT is
 * accepted and dropped.
 */
final readonly class PartitaIva
{
    private function __construct(public string $value) {}

    public static function tryFrom(string $value): ?self
    {
        $digits = strtoupper(preg_replace('/[\s.\-]/', '', $value) ?? '');

        if (str_starts_with($digits, 'IT')) {
            $digits = substr($digits, 2);
        }

        return self::checksumIsValid($digits) ? new self($digits) : null;
    }

    public static function isValid(string $value): bool
    {
        return self::tryFrom($value) !== null;
    }

    public static function checksumIsValid(string $digits): bool
    {
        if (preg_match('/^\d{11}$/', $digits) !== 1 || $digits === '00000000000') {
            return false;
        }

        $sum = 0;

        for ($index = 0; $index < 10; $index++) {
            $digit = (int) $digits[$index];

            if ($index % 2 === 1) {
                $digit *= 2;

                if ($digit > 9) {
                    $digit -= 9;
                }
            }

            $sum += $digit;
        }

        return (10 - $sum % 10) % 10 === (int) $digits[10];
    }

    public function withCountry(): string
    {
        return 'IT'.$this->value;
    }
}
