<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * The instruments of the portfolio: two kinds of bank cheque and three kinds of bill of exchange. Only the payable bill is a liability of the company.
 */
enum EffectType: string
{
    use HasValues;

    case ASSEGNO_BANCARIO = 'ASSEGNO_BANCARIO';
    case ASSEGNO_CIRCOLARE = 'ASSEGNO_CIRCOLARE';
    case PAGHERO = 'PAGHERO';
    case TRATTA_ACCETTATA = 'TRATTA_ACCETTATA';
    case CAMBIALE_PASSIVA = 'CAMBIALE_PASSIVA';

    public function isCheck(): bool
    {
        return $this === self::ASSEGNO_BANCARIO || $this === self::ASSEGNO_CIRCOLARE;
    }

    public function isBill(): bool
    {
        return ! $this->isCheck();
    }

    public function direction(): EffectDirection
    {
        return $this === self::CAMBIALE_PASSIVA ? EffectDirection::PASSIVO : EffectDirection::ATTIVO;
    }

    /** Whether the instrument carries the proportional stamp duty (the cheques do not). */
    public function bearsStampDuty(): bool
    {
        return $this->isBill();
    }
}
