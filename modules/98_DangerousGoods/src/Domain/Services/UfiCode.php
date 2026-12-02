<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Services;

/**
 * Unique Formula Identifier (CLP annex VIII): 16 alphanumeric characters written in four groups of four, XXXX-XXXX-XXXX-XXXX.
 */
final class UfiCode
{
    public const string PATTERN = '/^[A-Z0-9]{4}(-[A-Z0-9]{4}){3}$/';

    /** Upper case, separators dropped and the four groups restored; null when the value is not 16 alphanumeric characters. */
    public function normalize(?string $value): ?string
    {
        if ($value === null) {
            return null;
        }

        $compact = strtoupper((string) preg_replace('/[\s-]+/', '', $value));

        if (preg_match('/^[A-Z0-9]{16}$/', $compact) !== 1) {
            return null;
        }

        return implode('-', str_split($compact, 4));
    }

    public function isValid(?string $value): bool
    {
        return $value !== null && preg_match(self::PATTERN, $value) === 1;
    }
}
