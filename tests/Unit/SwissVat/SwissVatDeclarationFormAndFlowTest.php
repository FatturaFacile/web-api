<?php

declare(strict_types=1);

use Illuminate\Database\Eloquent\Collection;
use Modules\SwissVat\Domain\Enums\SwissVatDeclarationForm;
use Modules\SwissVat\Domain\Enums\SwissVatMethod;
use Modules\SwissVat\Models\SwissVatReturn;
use Modules\SwissVat\Models\SwissVatXmlExport;
use Modules\SwissVat\Services\SwissVatCalculatorService;
use Modules\SwissVat\Services\SwissVatDeclarationFlowService;
use Modules\SwissVat\Services\SwissVatRateCatalogService;

function swissVatSssInput(array $extra = []): array
{
    return $extra + [
        'period_from' => '2026-01-01',
        'period_to' => '2026-06-30',
        'accounting_method' => 'saldosteuersatz',
        'sss_rate_primary' => '6.20',
        'sales_lines' => [['net_amount' => '1000.00', 'tax_amount' => '81.00', 'tax_rate' => '8.10', 'afc_box' => '303']],
    ];
}

test('the declaration form follows the method and the number of Saldosteuersatz rates', function (): void {
    expect(SwissVatDeclarationForm::resolve(SwissVatMethod::Effective, false))->toBe(SwissVatDeclarationForm::Effective)
        ->and(SwissVatDeclarationForm::resolve(SwissVatMethod::Saldosteuersatz, false)->value)->toBe('051')
        ->and(SwissVatDeclarationForm::resolve(SwissVatMethod::Saldosteuersatz, true)->value)->toBe('052');
});

test('the calculator tags the return with form 050, 051 or 052', function (): void {
    $calculator = new SwissVatCalculatorService(new SwissVatRateCatalogService);

    $effective = $calculator->calculate(['accounting_method' => 'effective'] + swissVatSssInput());
    $single = $calculator->calculate(swissVatSssInput());
    $two = $calculator->calculate(swissVatSssInput(['sss_rate_secondary' => '2.10']));

    expect($effective['afc_boxes']['form'])->toBe('050')
        ->and($single['afc_boxes']['form'])->toBe('051')
        ->and($two['afc_boxes']['form'])->toBe('052')
        ->and(count($two['afc_boxes']['sss_rates']))->toBe(2);
});

test('the declaration flow reports prepare, validate, finalize and export with the next action', function (): void {
    $return = new SwissVatReturn;
    $return->forceFill(['id' => 'ret-1', 'period_label' => '2026-Q1', 'status' => 'validated', 'quadratura_passed' => true, 'afc_boxes' => ['form' => '050']]);
    $service = app(SwissVatDeclarationFlowService::class);

    $flow = $service->fromReturn($return, new Collection);

    expect($flow['form'])->toBe('050')
        ->and($flow['current_step'])->toBe('finalize')
        ->and($flow['next_action'])->toBe('finalize')
        ->and(array_column($flow['steps'], 'status'))->toBe(['completed', 'completed', 'current', 'pending']);

    $return->status = 'finalized';
    $export = new SwissVatXmlExport;
    $export->forceFill(['xsd_valid' => true, 'quadratura_passed' => true]);

    $done = $service->fromReturn($return, new Collection([$export]));

    expect($done['current_step'])->toBeNull()->and($done['next_action'])->toBeNull();
});
