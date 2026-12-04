<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;

/**
 * Where an effect stands. The allowed moves are in {@see EffectStateMachine}.
 */
enum EffectStatus: string
{
    use HasValues;

    case IN_PORTAFOGLIO = 'IN_PORTAFOGLIO';
    case GIRATO_A_FORNITORE = 'GIRATO_A_FORNITORE';
    case PRESENTATO_ALLO_SCONTO = 'PRESENTATO_ALLO_SCONTO';
    case PRESENTATO_AL_SBF = 'PRESENTATO_AL_SBF';
    case PRESENTATO_AL_DOPO_INCASSO = 'PRESENTATO_AL_DOPO_INCASSO';
    case VERSATO_IN_BANCA = 'VERSATO_IN_BANCA';
    case RINNOVATO = 'RINNOVATO';
    case INCASSATO = 'INCASSATO';
    case PAGATO = 'PAGATO';
    case RICHIAMATO = 'RICHIAMATO';
    case INSOLUTO = 'INSOLUTO';
    case PROTESTATO = 'PROTESTATO';

    /** The effect is with the bank (discount, SBF, after collection or cheque deposit). */
    public function isWithBank(): bool
    {
        return match ($this) {
            self::PRESENTATO_ALLO_SCONTO, self::PRESENTATO_AL_SBF, self::PRESENTATO_AL_DOPO_INCASSO, self::VERSATO_IN_BANCA => true,
            default => false,
        };
    }

    /** The effect draws on the discount / SBF castelletto of the bank. */
    public function drawsOnCastelletto(): bool
    {
        return $this === self::PRESENTATO_ALLO_SCONTO || $this === self::PRESENTATO_AL_SBF;
    }

    /** No move is possible any more. */
    public function isFinal(): bool
    {
        return match ($this) {
            self::RINNOVATO, self::INCASSATO, self::PAGATO, self::RICHIAMATO => true,
            default => false,
        };
    }

    /** The receivable of the customer is open again (unpaid or protested) and the case is being worked. */
    public function isException(): bool
    {
        return $this === self::INSOLUTO || $this === self::PROTESTATO;
    }
}
