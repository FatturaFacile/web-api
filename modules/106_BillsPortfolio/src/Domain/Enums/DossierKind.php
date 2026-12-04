<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * What the dossier records: the early recall by the customer or the company, the unpaid return from the bank, the formal protest.
 */
enum DossierKind: string
{
    use HasValues;

    case RICHIAMO = 'RICHIAMO';
    case INSOLUTO = 'INSOLUTO';
    case PROTESTATO = 'PROTESTATO';

    public function effectStatus(): EffectStatus
    {
        return match ($this) {
            self::RICHIAMO => EffectStatus::RICHIAMATO,
            self::INSOLUTO => EffectStatus::INSOLUTO,
            self::PROTESTATO => EffectStatus::PROTESTATO,
        };
    }

    /** Unpaid and protest block the commercial credit of the customer; a recall does not. */
    public function blocksCredit(): bool
    {
        return $this !== self::RICHIAMO;
    }
}
