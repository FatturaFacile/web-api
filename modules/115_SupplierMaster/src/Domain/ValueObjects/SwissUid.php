<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\ValueObjects;

/**
 * Swiss enterprise identification number (UID / IDE / IDI): CHE-123.456.789, optionally followed by the VAT register
 * suffix MWST, TVA or IVA. The ninth digit is a modulo 11 check digit over the first eight (weights 5 4 3 2 7 6 5 4).
 */
final readonly class SwissUid
{
    /** @var list<string> */
    public const array VatSuffixes = ['MWST', 'TVA', 'IVA'];

    private function __construct(public string $number, public ?string $vatSuffix) {}

    public static function tryFrom(string $value): ?self
    {
        $value = strtoupper(trim($value));

        if (preg_match('/^CHE[-\s]?(\d{3})[.\s]?(\d{3})[.\s]?(\d{3})(?:\s*(MWST|TVA|IVA))?$/', $value, $match) !== 1) {
            return null;
        }

        if (! self::checksumIsValid($match[1].$match[2].$match[3])) {
            return null;
        }

        return new self(sprintf('CHE-%s.%s.%s', $match[1], $match[2], $match[3]), $match[4] ?? null);
    }

    public static function isValid(string $value): bool
    {
        return self::tryFrom($value) !== null;
    }

    public static function checksumIsValid(string $digits): bool
    {
        if (preg_match('/^\d{9}$/', $digits) !== 1) {
            return false;
        }

        $sum = 0;

        foreach ([5, 4, 3, 2, 7, 6, 5, 4] as $index => $weight) {
            $sum += (int) $digits[$index] * $weight;
        }

        $check = 11 - ($sum % 11);

        if ($check === 11) {
            $check = 0;
        }

        return $check !== 10 && $check === (int) $digits[8];
    }

    /**
     * The number as used in the VAT register: CHE-123.456.789 MWST.
     */
    public function withSuffix(): string
    {
        return $this->vatSuffix === null ? $this->number : $this->number.' '.$this->vatSuffix;
    }

    /**
     * The nine digits without separators, the form the Zefix registry is queried with.
     */
    public function digits(): string
    {
        return preg_replace('/\D/', '', $this->number) ?? '';
    }
}
