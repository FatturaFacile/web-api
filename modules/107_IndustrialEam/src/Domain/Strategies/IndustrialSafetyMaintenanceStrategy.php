<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Strategies;

use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;

/**
 * The safety and statutory maintenance rules of a jurisdiction (Switzerland: SUVA / EKAS / OMacch; Italy: D.Lgs. 81/2008 Art. 71 and Allegato VI / VII).
 * It names the LOTO and inspection checklist templates, the statutory periodic inspections of the equipment classes, judges a completed work order and
 * shapes the register entry; the texts themselves come from the translation store.
 */
interface IndustrialSafetyMaintenanceStrategy
{
    public function jurisdiction(): Jurisdiction;

    /** Headline regulatory reference of the register. */
    public function regulationReference(): string;

    /**
     * Competent bodies that sign statutory inspections (SUVA, SVTI, INAIL, ARPA, ASL, notified body).
     *
     * @return list<string>
     */
    public function authorityBodies(): array;

    public function lotoTemplateCode(): string;

    public function inspectionTemplateCode(): string;

    /**
     * Statutory periodic inspections by type: the interval in months, the competent body and the legal reference.
     *
     * @return array<string, array{interval_months: int, body: string, reference: string}>
     */
    public function statutoryInspections(): array;

    public function inspectionReference(string $inspectionType): string;

    public function evaluateOutcome(RegisterContext $context): InspectionOutcome;

    /**
     * Jurisdiction specific part of the checklist snapshot stored in the register entry.
     *
     * @return array<string, mixed>
     */
    public function snapshot(RegisterContext $context, InspectionOutcome $outcome): array;

    /**
     * Compliance findings of an asset (codes of the translation group EAM.REG.FINDING.*).
     *
     * @return list<string>
     */
    public function findings(TaxCreditProgram $program, ?string $appraisalReference): array;
}
