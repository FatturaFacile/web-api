<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\ValueObjects;

/**
 * A device identifier read at the counter: a 15 digit IMEI checked with the Luhn algorithm, or any other serial number. The 8 leading digits
 * of an IMEI are the Type Allocation Code (TAC) that names brand and model.
 */
final readonly class ImeiNumber
{
    private function __construct(public string $value, public bool $isImei, public bool $luhnValid) {}

    public static function from(string $raw): self
    {
        $value = strtoupper(trim($raw));
        $digits = preg_replace('/[\s\-\/]/', '', $value) ?? '';

        if (preg_match('/^\d{15}$/', $digits) === 1) {
            return new self($digits, true, self::luhn($digits));
        }

        return new self($value, false, false);
    }

    /** An IMEI must pass the Luhn check; a serial number has no check digit and is accepted as typed. */
    public function isAcceptable(): bool
    {
        return $this->isImei ? $this->luhnValid : $this->value !== '';
    }

    public function tac(): ?string
    {
        return $this->isImei ? substr($this->value, 0, 8) : null;
    }

    public static function luhn(string $digits): bool
    {
        if ($digits === '' || preg_match('/^\d+$/', $digits) !== 1) {
            return false;
        }

        $sum = 0;

        foreach (array_reverse(str_split($digits)) as $index => $char) {
            $digit = (int) $char;

            if ($index % 2 === 1) {
                $digit *= 2;
                $digit = $digit > 9 ? $digit - 9 : $digit;
            }

            $sum += $digit;
        }

        return $sum % 10 === 0;
    }
}
