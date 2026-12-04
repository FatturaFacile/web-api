<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum InterestType: string
{
    use HasValues;

    case FIXED = 'fixed';
    case FLOATING_EURIBOR_3M = 'floating_euribor_3m';
    case FLOATING_EURIBOR_6M = 'floating_euribor_6m';
    case FLOATING_SARON_COMPOUND = 'floating_saron_compound';

    public function isFloating(): bool
    {
        return $this !== self::FIXED;
    }

    public function benchmark(): ?ReferenceBenchmark
    {
        return match ($this) {
            self::FIXED => null,
            self::FLOATING_EURIBOR_3M => ReferenceBenchmark::EURIBOR_3M,
            self::FLOATING_EURIBOR_6M => ReferenceBenchmark::EURIBOR_6M,
            self::FLOATING_SARON_COMPOUND => ReferenceBenchmark::SARON,
        };
    }
}
