<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Services;

/**
 * Repertory fee (onorario repertoriale) from the bracket schedule, the Tassa di Archivio (10 % of the fee) and the Cassa Nazionale del Notariato
 * contribution, in cents. Brackets: fixed amount plus a percent of the value over `from`; the last bracket is open ended (`to` null).
 */
final class NotarialFeeRules
{
    /**
     * @param  list<array{from: float|int|string, to: float|int|string|null, fixed: float|int|string, percent: float|int|string}>  $brackets
     */
    public function repertoryFeeCents(float|int $value, array $brackets): int
    {
        $valueCents = (int) round($value * 100);
        $sorted = $brackets;
        usort($sorted, static fn (array $a, array $b): int => (float) $a['from'] <=> (float) $b['from']);
        $chosen = null;

        foreach ($sorted as $bracket) {
            $from = (int) round((float) $bracket['from'] * 100);
            $to = $bracket['to'] === null ? null : (int) round((float) $bracket['to'] * 100);

            if ($valueCents >= $from && ($to === null || $valueCents < $to)) {
                $chosen = $bracket;
                break;
            }
        }

        $chosen ??= $sorted === [] ? null : $sorted[array_key_last($sorted)];

        if ($chosen === null) {
            return 0;
        }

        $over = max(0, $valueCents - (int) round((float) $chosen['from'] * 100));

        return (int) round((float) $chosen['fixed'] * 100) + (int) round($over * (float) $chosen['percent'] / 100);
    }

    public function archiveTaxCents(int $feeCents, float $ratePercent): int
    {
        return (int) round($feeCents * $ratePercent / 100);
    }

    public function cassaCents(int $feeCents, float $ratePercent): int
    {
        return (int) round($feeCents * $ratePercent / 100);
    }
}
