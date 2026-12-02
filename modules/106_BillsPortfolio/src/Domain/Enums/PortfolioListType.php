<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * Kind of bank presentation list (distinta) and the status the presented effects take.
 */
enum PortfolioListType: string
{
    use HasValues;

    case DISTINTA_SCONTO = 'DISTINTA_SCONTO';
    case DISTINTA_SBF = 'DISTINTA_SBF';
    case DISTINTA_DOPO_INCASSO = 'DISTINTA_DOPO_INCASSO';
    case DISTINTA_VERSAMENTO_ASSEGNI = 'DISTINTA_VERSAMENTO_ASSEGNI';

    public function effectStatus(): EffectStatus
    {
        return match ($this) {
            self::DISTINTA_SCONTO => EffectStatus::PRESENTATO_ALLO_SCONTO,
            self::DISTINTA_SBF => EffectStatus::PRESENTATO_AL_SBF,
            self::DISTINTA_DOPO_INCASSO => EffectStatus::PRESENTATO_AL_DOPO_INCASSO,
            self::DISTINTA_VERSAMENTO_ASSEGNI => EffectStatus::VERSATO_IN_BANCA,
        };
    }

    /** The list uses the castelletto of the bank. */
    public function usesCastelletto(): bool
    {
        return $this === self::DISTINTA_SCONTO || $this === self::DISTINTA_SBF;
    }

    /** Only cheques go in a deposit list; only bills go in a discount or after collection list. */
    public function accepts(EffectType $type): bool
    {
        return match ($this) {
            self::DISTINTA_VERSAMENTO_ASSEGNI => $type->isCheck(),
            self::DISTINTA_SCONTO, self::DISTINTA_DOPO_INCASSO => $type->isBill() && $type !== EffectType::CAMBIALE_PASSIVA,
            self::DISTINTA_SBF => $type !== EffectType::CAMBIALE_PASSIVA,
        };
    }
}
