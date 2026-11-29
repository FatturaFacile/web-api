<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use DateTimeImmutable;
use Modules\EquineVertical\Domain\Enums\AdministrationRoute;

/**
 * FEI Clean Sport competition clearance: the horse may compete once the longer of the detection time of the route and the clinical
 * withdrawal time has elapsed after the administration. An intra-articular dose uses the (longer) intra-articular detection time when the
 * catalogue carries one.
 */
final class FeiAntidopingCalculator
{
    /**
     * @param  array{detection_time_hours: int, ia_detection_time_hours: int|null, withdrawal_time_hours: int}  $substance
     * @return array{detection_time_hours: int, withdrawal_time_hours: int, clearance_at: DateTimeImmutable}
     */
    public function calculate(array $substance, AdministrationRoute $route, DateTimeImmutable $administeredAt): array
    {
        $detection = $route === AdministrationRoute::INTRA_ARTICULAR && $substance['ia_detection_time_hours'] !== null
            ? $substance['ia_detection_time_hours']
            : $substance['detection_time_hours'];
        $withdrawal = $substance['withdrawal_time_hours'];
        $hours = max($detection, $withdrawal);

        return [
            'detection_time_hours' => $detection,
            'withdrawal_time_hours' => $withdrawal,
            'clearance_at' => $administeredAt->modify('+'.$hours.' hours'),
        ];
    }
}
