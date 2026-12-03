<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Services;

use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus as S;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;

/**
 * The strict state machine of the effects. A receivable starts in the vault (IN_PORTAFOGLIO) and leaves it by endorsement, bank presentation (discount,
 * SBF, after collection, cheque deposit), renewal or collection. What comes back from the bank is collected, recalled, unpaid or protested; an unpaid
 * can still be protested, collected or renewed, a protested effect can still be collected or renewed. A payable bill is paid, renewed or protested.
 * The final states (collected, paid, renewed, recalled) accept no move.
 */
final class EffectStateMachine
{
    /**
     * @return list<S>
     */
    public static function allowed(S $from, EffectDirection $direction): array
    {
        if ($direction === EffectDirection::PASSIVO) {
            return match ($from) {
                S::IN_PORTAFOGLIO => [S::PAGATO, S::RINNOVATO, S::PROTESTATO],
                S::PROTESTATO => [S::PAGATO, S::RINNOVATO],
                default => [],
            };
        }

        return match ($from) {
            S::IN_PORTAFOGLIO => [S::GIRATO_A_FORNITORE, S::PRESENTATO_ALLO_SCONTO, S::PRESENTATO_AL_SBF, S::PRESENTATO_AL_DOPO_INCASSO, S::VERSATO_IN_BANCA, S::RINNOVATO, S::INCASSATO],
            S::GIRATO_A_FORNITORE, S::PRESENTATO_ALLO_SCONTO, S::PRESENTATO_AL_SBF, S::PRESENTATO_AL_DOPO_INCASSO, S::VERSATO_IN_BANCA => [S::INCASSATO, S::RICHIAMATO, S::INSOLUTO, S::PROTESTATO],
            S::INSOLUTO => [S::PROTESTATO, S::INCASSATO, S::RINNOVATO],
            S::PROTESTATO => [S::INCASSATO, S::RINNOVATO],
            default => [],
        };
    }

    public static function can(S $from, S $to, EffectType $type): bool
    {
        if (! in_array($to, self::allowed($from, $type->direction()), true)) {
            return false;
        }

        return self::typeAccepts($type, $to);
    }

    /**
     * @throws PortfolioException illegal_transition
     */
    public static function assert(S $from, S $to, EffectType $type): void
    {
        if (! self::can($from, $to, $type)) {
            throw PortfolioException::because('illegal_transition', ['from' => $from->value, 'to' => $to->value, 'type' => $type->value]);
        }
    }

    /**
     * Cheques are deposited (or sent to the SBF), never discounted, collected after or renewed; bills are never deposited as cheques.
     */
    private static function typeAccepts(EffectType $type, S $to): bool
    {
        return match ($to) {
            S::VERSATO_IN_BANCA => $type->isCheck(),
            S::PRESENTATO_ALLO_SCONTO, S::PRESENTATO_AL_DOPO_INCASSO, S::RINNOVATO => $type->isBill(),
            default => true,
        };
    }
}
