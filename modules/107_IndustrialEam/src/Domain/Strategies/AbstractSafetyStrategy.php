<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Strategies;

use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;

/**
 * Shared judgement of a work order: an explicit outcome of the inspector wins; a work order that needs LOTO without a signed permit is non compliant and
 * blocks the machine; an incomplete lockout checklist is compliant with notes; everything else is compliant.
 */
abstract class AbstractSafetyStrategy implements IndustrialSafetyMaintenanceStrategy
{
    public function evaluateOutcome(RegisterContext $context): InspectionOutcome
    {
        if ($context->outcomeOverride !== null) {
            return $context->outcomeOverride;
        }

        if ($context->requiresLoto && ! $context->permitSigned) {
            return InspectionOutcome::NonCompliantBlocked;
        }

        if ($context->requiresLoto && $context->lotoStepsDone < $context->lotoStepsTotal) {
            return InspectionOutcome::CompliantWithNotes;
        }

        return InspectionOutcome::Compliant;
    }

    public function snapshot(RegisterContext $context, InspectionOutcome $outcome): array
    {
        return [
            'work_order_number' => $context->workOrderNumber,
            'maintenance_type' => $context->maintenanceType,
            'asset_code' => $context->assetCode,
            'asset_name' => $context->assetName,
            'loto' => [
                'required' => $context->requiresLoto,
                'permit_signed' => $context->permitSigned,
                'steps_done' => $context->lotoStepsDone,
                'steps_total' => $context->lotoStepsTotal,
                'template' => $this->lotoTemplateCode(),
            ],
            'downtime_minutes' => $context->downtimeMinutes,
            'regulation' => $this->regulationReference(),
            'outcome' => $outcome->value,
        ];
    }

    public function findings(TaxCreditProgram $program, ?string $appraisalReference): array
    {
        return [];
    }

    public function inspectionReference(string $inspectionType): string
    {
        return $this->statutoryInspections()[$inspectionType]['reference'] ?? $this->regulationReference();
    }
}
