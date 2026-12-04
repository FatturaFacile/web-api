<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Fiscal jurisdiction of a terminal. Switzerland rounds the cash part to 0.05 CHF.
 */
enum Jurisdiction: string
{
    use HasValues;

    case IT = 'IT';
    case CH = 'CH';

    public function roundsCash(): bool
    {
        return $this === self::CH;
    }

    public function currency(): string
    {
        return match ($this) {
            self::IT => 'EUR',
            self::CH => 'CHF',
        };
    }
}
