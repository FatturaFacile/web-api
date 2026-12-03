<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Direct debit scheme of a mandate.
 */
enum SchemeType: string
{
    use HasValues;

    case SEPA_SDD_CORE = 'SEPA_SDD_CORE';
    case SEPA_SDD_B2B = 'SEPA_SDD_B2B';
    case CH_LSV_PLUS = 'CH_LSV_PLUS';
    case CH_POSTFINANCE_BDD = 'CH_POSTFINANCE_BDD';

    public function isSepa(): bool
    {
        return $this === self::SEPA_SDD_CORE || $this === self::SEPA_SDD_B2B;
    }

    public function isSwiss(): bool
    {
        return ! $this->isSepa();
    }

    /** ISO 20022 local instrument of the SEPA schemes. */
    public function localInstrument(): ?string
    {
        return match ($this) {
            self::SEPA_SDD_CORE => 'CORE',
            self::SEPA_SDD_B2B => 'B2B',
            default => null,
        };
    }

    public function batchType(): BatchType
    {
        return match ($this) {
            self::SEPA_SDD_CORE, self::SEPA_SDD_B2B => BatchType::SEPA_SDD_PAIN_008,
            self::CH_LSV_PLUS => BatchType::CH_LSV_PLUS,
            self::CH_POSTFINANCE_BDD => BatchType::CH_POSTFINANCE_BDD,
        };
    }
}
