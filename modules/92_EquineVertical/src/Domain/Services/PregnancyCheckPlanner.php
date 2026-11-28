<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use DateTimeImmutable;

/**
 * Pregnancy check calendar after an insemination (14, 28 and 45 days) and the expected foaling date.
 */
final class PregnancyCheckPlanner
{
    /**
     * @return list<array{day: int, due_on: string, performed_on: string|null, positive: bool|null, twins: bool|null, twin_reduction: bool|null}>
     */
    public function schedule(DateTimeImmutable $insemination): array
    {
        return array_map(static fn (int $day): array => [
            'day' => $day,
            'due_on' => $insemination->modify('+'.$day.' days')->format('Y-m-d'),
            'performed_on' => null,
            'positive' => null,
            'twins' => null,
            'twin_reduction' => null,
        ], array_map('intval', (array) config('equine_vertical.reproduction.pregnancy_check_days')));
    }

    public function expectedFoaling(DateTimeImmutable $insemination): DateTimeImmutable
    {
        return $insemination->modify('+'.(int) config('equine_vertical.reproduction.gestation_days').' days');
    }
}
