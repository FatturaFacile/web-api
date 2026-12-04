<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\ValueObjects;

/**
 * Italian tax code: 16 alphanumeric characters for individuals (with the check letter, omocodia included) or the
 * 11-digit number of a company, which follows the partita IVA check.
 */
final readonly class CodiceFiscale
{
    private function __construct(public string $value) {}

    public static function tryFrom(string $value): ?self
    {
        $code = strtoupper(preg_replace('/\s+/', '', $value) ?? '');

        if (preg_match('/^\d{11}$/', $code) === 1) {
            return PartitaIva::checksumIsValid($code) ? new self($code) : null;
        }

        $pattern = '/^[A-Z]{6}[0-9LMNPQRSTUV]{2}[A-EHLMPR-T][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$/';

        if (preg_match($pattern, $code) !== 1) {
            return null;
        }

        return ItalianCheckLetter::compute(substr($code, 0, 15)) === $code[15] ? new self($code) : null;
    }

    public static function isValid(string $value): bool
    {
        return self::tryFrom($value) !== null;
    }

    public function isCompany(): bool
    {
        return strlen($this->value) === 11;
    }
}
