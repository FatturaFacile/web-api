<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Strategies;

use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;

/**
 * Italy: D.Lgs. 81/2008 Art. 71 (the employer keeps work equipment in safe condition and has it maintained, with the control register of the machines) and
 * Allegato VI (use of work equipment), Allegato VII (periodic verifications by INAIL, then ASL / ARPA or a qualified body) and DPR 462/2001 (earthing and
 * lightning protection). It also tracks the sworn appraisal (perizia giurata / asseverazione) of the machines bought under Industria 4.0 / Transizione 5.0:
 * a machine without the appraisal reference puts the tax credit at risk, and a work order on such a machine records whether the interconnected, digitally
 * controlled configuration was preserved. The intervals are reference values the company can override per asset with an inspection schedule.
 */
final class ItDlgs81AllegatoVIMacchineInailStrategy extends AbstractSafetyStrategy
{
    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::ItDlgs81;
    }

    public function regulationReference(): string
    {
        return 'D.Lgs. 81/2008 Art. 71 · Allegato VI · Allegato VII · DPR 462/2001';
    }

    public function authorityBodies(): array
    {
        return ['INAIL', 'ARPA', 'ASL', 'Organismo notificato'];
    }

    public function lotoTemplateCode(): string
    {
        return 'LOTO_IT_DLGS81';
    }

    public function inspectionTemplateCode(): string
    {
        return 'INSP_IT_ALLEGATO_VI';
    }

    public function statutoryInspections(): array
    {
        return [
            'lifting_crane' => ['interval_months' => 12, 'body' => 'INAIL / ASL', 'reference' => 'D.Lgs. 81/2008 Allegato VII · gru e apparecchi di sollevamento'],
            'forklift' => ['interval_months' => 12, 'body' => 'INAIL / ASL', 'reference' => 'D.Lgs. 81/2008 Allegato VII · carrelli elevatori semoventi'],
            'pressure_equipment' => ['interval_months' => 24, 'body' => 'INAIL / ASL', 'reference' => 'D.Lgs. 81/2008 Allegato VII · DM 11/04/2011 · attrezzature a pressione'],
            'grounding' => ['interval_months' => 60, 'body' => 'ARPA / ASL / Organismo notificato', 'reference' => 'DPR 462/2001 · impianti di messa a terra'],
            'machine_register' => ['interval_months' => 12, 'body' => 'Datore di lavoro', 'reference' => 'D.Lgs. 81/2008 Art. 71 c. 8 · registro di controllo delle macchine'],
        ];
    }

    public function snapshot(RegisterContext $context, InspectionOutcome $outcome): array
    {
        return parent::snapshot($context, $outcome) + [
            'jurisdiction_rules' => [
                'control_register' => 'D.Lgs. 81/2008 Art. 71 · Allegato VI',
                'tax_credit' => [
                    'program' => $context->taxCreditProgram->value,
                    'appraisal_reference' => $context->appraisalReference,
                    'appraisal_date' => $context->appraisalDate,
                    'configuration_preserved' => ! $outcome->blocksOperation(),
                ],
            ],
        ];
    }

    public function evaluateOutcome(RegisterContext $context): InspectionOutcome
    {
        $outcome = parent::evaluateOutcome($context);

        if ($outcome === InspectionOutcome::Compliant && $context->taxCreditProgram->isActive() && ($context->appraisalReference === null || $context->appraisalReference === '')) {
            return InspectionOutcome::CompliantWithNotes;
        }

        return $outcome;
    }

    public function findings(TaxCreditProgram $program, ?string $appraisalReference): array
    {
        return $program->isActive() && ($appraisalReference === null || $appraisalReference === '') ? ['missing_appraisal'] : [];
    }
}
