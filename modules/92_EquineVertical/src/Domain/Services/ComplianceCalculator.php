<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use DateTimeImmutable;
use Modules\EquineVertical\Domain\Enums\ComplianceStatus;

/**
 * Next due dates and status of the health deadlines of a horse (FEI influenza, EHV, Coggins, deworming, dentistry, farrier).
 */
final class ComplianceCalculator
{
    /** FEI influenza: last booster + 6 months + the planning buffer. */
    public function nextFluDue(DateTimeImmutable $lastVaccination): DateTimeImmutable
    {
        return $lastVaccination
            ->modify('+'.(int) config('equine_vertical.compliance.fei_flu_interval_months').' months')
            ->modify('+'.(int) config('equine_vertical.compliance.fei_flu_buffer_days').' days');
    }

    public function nextEhvDue(DateTimeImmutable $lastVaccination): DateTimeImmutable
    {
        return $lastVaccination->modify('+'.(int) config('equine_vertical.compliance.ehv_interval_months').' months');
    }

    public function nextCogginsDue(DateTimeImmutable $lastTest): DateTimeImmutable
    {
        return $lastTest->modify('+'.(int) config('equine_vertical.compliance.coggins_interval_months').' months');
    }

    /**
     * @return array{status: ComplianceStatus, days_left: int|null}
     */
    public function status(?DateTimeImmutable $due, DateTimeImmutable $today): array
    {
        if ($due === null) {
            return ['status' => ComplianceStatus::MISSING, 'days_left' => null];
        }

        $left = (int) $today->setTime(0, 0)->diff($due->setTime(0, 0))->format('%r%a');

        return [
            'status' => match (true) {
                $left < 0 => ComplianceStatus::OVERDUE,
                $left <= (int) config('equine_vertical.compliance.due_soon_days') => ComplianceStatus::DUE_SOON,
                default => ComplianceStatus::OK,
            },
            'days_left' => $left,
        ];
    }
}
