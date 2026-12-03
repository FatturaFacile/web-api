<?php

declare(strict_types=1);

use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\Strategies\ChSuvaEkAsPrSGMacchineStrategy;
use Modules\IndustrialEam\Domain\Strategies\ItDlgs81AllegatoVIMacchineInailStrategy;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;

function eamContext(array $overrides = []): RegisterContext
{
    $values = array_merge([
        'requiresLoto' => true, 'permitSigned' => true, 'done' => 8, 'total' => 8, 'program' => TaxCreditProgram::None, 'appraisal' => null, 'override' => null,
    ], $overrides);

    return new RegisterContext('CNC-01', 'CNC machining centre', 'CorrectiveBreakdown', 'EAM-2028-000001', $values['requiresLoto'], $values['permitSigned'], $values['done'], $values['total'], 45, $values['program'], $values['appraisal'], null, $values['override']);
}

it('maps the country of the company to its jurisdiction', function (): void {
    expect(Jurisdiction::forCountry('CH'))->toBe(Jurisdiction::ChSuva)
        ->and(Jurisdiction::forCountry('ch'))->toBe(Jurisdiction::ChSuva)
        ->and(Jurisdiction::forCountry('IT'))->toBe(Jurisdiction::ItDlgs81)
        ->and(Jurisdiction::forCountry(null))->toBe(Jurisdiction::ItDlgs81);
});

it('judges a work order the same way in both jurisdictions: LOTO permit, checklist and explicit outcome', function (): void {
    foreach ([new ChSuvaEkAsPrSGMacchineStrategy, new ItDlgs81AllegatoVIMacchineInailStrategy] as $strategy) {
        expect($strategy->evaluateOutcome(eamContext()))->toBe(InspectionOutcome::Compliant)
            ->and($strategy->evaluateOutcome(eamContext(['permitSigned' => false])))->toBe(InspectionOutcome::NonCompliantBlocked)
            ->and($strategy->evaluateOutcome(eamContext(['done' => 5])))->toBe(InspectionOutcome::CompliantWithNotes)
            ->and($strategy->evaluateOutcome(eamContext(['requiresLoto' => false, 'permitSigned' => false, 'done' => 0, 'total' => 0])))->toBe(InspectionOutcome::Compliant)
            ->and($strategy->evaluateOutcome(eamContext(['permitSigned' => false, 'override' => InspectionOutcome::Compliant])))->toBe(InspectionOutcome::Compliant);
    }
});

it('uses the SUVA / EKAS lockout and inspection templates in Switzerland', function (): void {
    $strategy = new ChSuvaEkAsPrSGMacchineStrategy;

    expect($strategy->jurisdiction())->toBe(Jurisdiction::ChSuva)
        ->and($strategy->lotoTemplateCode())->toBe('LOTO_CH_SUVA')
        ->and($strategy->inspectionTemplateCode())->toBe('INSP_CH_OMACCH')
        ->and($strategy->authorityBodies())->toContain('SUVA', 'SVTI')
        ->and($strategy->regulationReference())->toContain('SUVA')->toContain('OMacch')
        ->and(array_keys($strategy->statutoryInspections()))->toBe(['pressure_vessel', 'lifting_equipment', 'forklift', 'machine_safety'])
        ->and($strategy->statutoryInspections()['pressure_vessel']['interval_months'])->toBe(60)
        ->and($strategy->statutoryInspections()['lifting_equipment']['interval_months'])->toBe(12)
        ->and($strategy->inspectionReference('forklift'))->toContain('VUV')
        ->and($strategy->inspectionReference('unknown_type'))->toBe($strategy->regulationReference())
        ->and($strategy->snapshot(eamContext(), InspectionOutcome::Compliant)['jurisdiction_rules']['stop_to_danger_checklist'])->toBe('LOTO_CH_SUVA');
});

it('uses D.Lgs. 81/08 Art. 71, Allegato VI and the INAIL / ARPA / ASL verifications in Italy', function (): void {
    $strategy = new ItDlgs81AllegatoVIMacchineInailStrategy;

    expect($strategy->jurisdiction())->toBe(Jurisdiction::ItDlgs81)
        ->and($strategy->lotoTemplateCode())->toBe('LOTO_IT_DLGS81')
        ->and($strategy->inspectionTemplateCode())->toBe('INSP_IT_ALLEGATO_VI')
        ->and($strategy->authorityBodies())->toContain('INAIL', 'ARPA', 'ASL')
        ->and($strategy->regulationReference())->toContain('Art. 71')->toContain('Allegato VI')
        ->and(array_keys($strategy->statutoryInspections()))->toBe(['lifting_crane', 'forklift', 'pressure_equipment', 'grounding', 'machine_register'])
        ->and($strategy->statutoryInspections()['grounding']['interval_months'])->toBe(60)
        ->and($strategy->statutoryInspections()['grounding']['reference'])->toContain('DPR 462/2001');
});

it('tracks the sworn appraisal of the Industria 4.0 / Transizione 5.0 machines', function (): void {
    $strategy = new ItDlgs81AllegatoVIMacchineInailStrategy;

    $withoutAppraisal = eamContext(['program' => TaxCreditProgram::Industria40]);
    $withAppraisal = eamContext(['program' => TaxCreditProgram::Transizione50, 'appraisal' => 'PG-2028-0001']);

    expect($strategy->evaluateOutcome($withoutAppraisal))->toBe(InspectionOutcome::CompliantWithNotes)
        ->and($strategy->evaluateOutcome($withAppraisal))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->findings(TaxCreditProgram::Industria40, null))->toBe(['missing_appraisal'])
        ->and($strategy->findings(TaxCreditProgram::Industria40, ''))->toBe(['missing_appraisal'])
        ->and($strategy->findings(TaxCreditProgram::Industria40, 'PG-1'))->toBe([])
        ->and($strategy->findings(TaxCreditProgram::None, null))->toBe([])
        ->and($strategy->snapshot($withAppraisal, InspectionOutcome::Compliant)['jurisdiction_rules']['tax_credit'])->toMatchArray([
            'program' => 'transizione_5_0', 'appraisal_reference' => 'PG-2028-0001', 'configuration_preserved' => true,
        ])
        ->and($strategy->snapshot(eamContext(['permitSigned' => false, 'program' => TaxCreditProgram::Industria40]), InspectionOutcome::NonCompliantBlocked)['jurisdiction_rules']['tax_credit']['configuration_preserved'])->toBeFalse();
});

it('does not track the tax credit in Switzerland', function (): void {
    expect((new ChSuvaEkAsPrSGMacchineStrategy)->findings(TaxCreditProgram::Industria40, null))->toBe([]);
});
