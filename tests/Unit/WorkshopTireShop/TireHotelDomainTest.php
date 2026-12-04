<?php

declare(strict_types=1);

use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Domain\Services\DepositCodeFormatter;
use Modules\WorkshopTireShop\Domain\Services\InvoiceCalculator;
use Modules\WorkshopTireShop\Domain\Services\TreadDepthEvaluator;
use Modules\WorkshopTireShop\Domain\Services\ZplLabelRenderer;
use Modules\WorkshopTireShop\Domain\ValueObjects\LabelData;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;

/**
 * @param  array<string, float|null>  $depths
 * @return list<string> codes of the alerts
 */
function wtsAlertCodes(SeasonType $season, array $depths): array
{
    return array_map(static fn ($alert): string => $alert->position->value.':'.$alert->code, (new TreadDepthEvaluator)->evaluate($season, $depths));
}

test('a tread depth below 1.6 mm is a danger and exactly 1.6 mm is not', function (): void {
    expect(wtsAlertCodes(SeasonType::SUMMER, ['fl' => 1.6, 'fr' => 1.59, 'rl' => 1.5, 'rr' => 1.7]))
        ->toBe(['fr:tread.below_legal_minimum', 'rl:tread.below_legal_minimum']);
});

test('below 4.0 mm warns for winter and all season sets only, and exactly 4.0 mm does not', function (): void {
    $depths = ['fl' => 4.0, 'fr' => 3.9, 'rl' => 6.0, 'rr' => 1.0];

    expect(wtsAlertCodes(SeasonType::WINTER, $depths))->toBe(['fr:tread.below_winter_recommended', 'rr:tread.below_legal_minimum'])
        ->and(wtsAlertCodes(SeasonType::ALL_SEASON, $depths))->toBe(['fr:tread.below_winter_recommended', 'rr:tread.below_legal_minimum'])
        ->and(wtsAlertCodes(SeasonType::SUMMER, $depths))->toBe(['rr:tread.below_legal_minimum']);
});

test('a wheel without a reading raises nothing and an alert carries its severity and position code', function (): void {
    expect(wtsAlertCodes(SeasonType::WINTER, ['fl' => null, 'fr' => null]))->toBe([]);

    $alerts = (new TreadDepthEvaluator)->evaluate(SeasonType::WINTER, ['rl' => 3.0]);

    expect($alerts[0]->toArray())->toBe(['code' => 'tread.below_winter_recommended', 'severity' => 'warning', 'position' => 'rl', 'position_code' => 'PS', 'depth_mm' => 3.0, 'threshold_mm' => 4.0]);
});

test('the wheel positions map to the label codes AS, AD, PS, PD', function (): void {
    expect(array_map(static fn (WheelPosition $position): string => $position->labelCode(), WheelPosition::cases()))->toBe(['AS', 'AD', 'PS', 'PD'])
        ->and(WheelPosition::FL->treadColumn())->toBe('tread_depth_fl_mm');
});

test('the ZPL set has four labels with plate, bin, position, size, DOT, QR code and Code 128', function (): void {
    $data = new LabelData('TI123456', 'HG-2027-00001', 'MAG-TIRE-A01-R01-S01-B01', '205/55 R16 91H', '2223', 'Winter', ['bin' => 'Bin', 'position' => 'Pos.', 'dot' => 'DOT', 'season' => 'Season']);
    $labels = (new ZplLabelRenderer)->renderSet($data);

    expect($labels)->toHaveCount(4)
        ->and(array_column($labels, 'position_code'))->toBe(['AS', 'AD', 'PS', 'PD'])
        ->and(array_column($labels, 'position'))->toBe(['fl', 'fr', 'rl', 'rr']);

    foreach ($labels as $label) {
        expect($label['zpl'])->toStartWith('^XA')
            ->and(rtrim($label['zpl']))->toEndWith('^XZ')
            ->and($label['zpl'])->toContain('TI123456')
            ->and($label['zpl'])->toContain('MAG-TIRE-A01-R01-S01-B01')
            ->and($label['zpl'])->toContain('205/55 R16 91H')
            ->and($label['zpl'])->toContain('^BQN')
            ->and($label['zpl'])->toContain('^BCN')
            ->and($label['zpl'])->toContain('QA,HG-2027-00001|'.$label['position_code'].'|TI123456');
    }

    expect($labels[2]['zpl'])->toContain('^FDPS^FS');
});

test('ZPL special characters cannot break out of their field', function (): void {
    $renderer = new ZplLabelRenderer;

    expect($renderer->field('TI^123~_'))->toBe('TI_5E123_7E_5F')
        ->and($renderer->field('a\\b'))->toBe('a_5Cb')
        ->and($renderer->field("Müller\n"))->toBe('M_C3_BCller ')
        ->and($renderer->field('^FO0,0^FDhacked^FS'))->not->toContain('^');

    $data = new LabelData('A^B', 'HG-2027-00002', null, '195/65 R15', null, 'Summer', ['bin' => 'Bin', 'position' => 'Pos.', 'dot' => 'DOT', 'season' => 'Season']);

    foreach ($renderer->renderSet($data) as $label) {
        expect(substr_count($label['zpl'], '^XA'))->toBe(1)->and(substr_count($label['zpl'], '^XZ'))->toBe(1)->and($label['zpl'])->toContain('A_5EB');
    }
});

test('the deposit code is prefix, year and a padded number', function (): void {
    expect(DepositCodeFormatter::format('HG', 2027, 1))->toBe('HG-2027-00001')
        ->and(DepositCodeFormatter::format('WO', 2027, 123456))->toBe('WO-2027-123456')
        ->and(DepositCodeFormatter::format('HG', 2027, 7, 3))->toBe('HG-2027-007');
});

test('the deposit status machine follows checked in, picking requested, prepared, checked out', function (): void {
    expect(DepositStatus::CHECKED_IN->canTransitionTo(DepositStatus::PICKING_REQUESTED))->toBeTrue()
        ->and(DepositStatus::CHECKED_IN->canTransitionTo(DepositStatus::CHECKED_OUT))->toBeFalse()
        ->and(DepositStatus::CHECKED_IN->canTransitionTo(DepositStatus::PREPARED_FOR_BAY))->toBeFalse()
        ->and(DepositStatus::PICKING_REQUESTED->canTransitionTo(DepositStatus::PREPARED_FOR_BAY))->toBeTrue()
        ->and(DepositStatus::PICKING_REQUESTED->canTransitionTo(DepositStatus::CHECKED_OUT))->toBeFalse()
        ->and(DepositStatus::PREPARED_FOR_BAY->canTransitionTo(DepositStatus::CHECKED_OUT))->toBeTrue()
        ->and(DepositStatus::PREPARED_FOR_BAY->canTransitionTo(DepositStatus::CHECKED_IN))->toBeTrue()
        ->and(DepositStatus::CHECKED_OUT->allowedTransitions())->toBe([])
        ->and(DepositStatus::DISPOSED->allowedTransitions())->toBe([])
        ->and(DepositStatus::occupyingValues())->toBe(['checked_in', 'picking_requested', 'prepared_for_bay']);
});

test('the work order status machine ends in invoiced or cancelled', function (): void {
    expect(WorkOrderStatus::DRAFT->canTransitionTo(WorkOrderStatus::BOOKED))->toBeTrue()
        ->and(WorkOrderStatus::DRAFT->canTransitionTo(WorkOrderStatus::COMPLETED))->toBeFalse()
        ->and(WorkOrderStatus::BOOKED->canTransitionTo(WorkOrderStatus::CHECKED_IN))->toBeTrue()
        ->and(WorkOrderStatus::IN_PROGRESS->canTransitionTo(WorkOrderStatus::COMPLETED))->toBeTrue()
        ->and(WorkOrderStatus::COMPLETED->canTransitionTo(WorkOrderStatus::INVOICED))->toBeTrue()
        ->and(WorkOrderStatus::COMPLETED->canTransitionTo(WorkOrderStatus::CANCELLED))->toBeFalse()
        ->and(WorkOrderStatus::INVOICED->allowedTransitions())->toBe([])
        ->and(WorkOrderStatus::CANCELLED->allowedTransitions())->toBe([])
        ->and(WorkOrderStatus::holdingValues())->toBe(['booked', 'checked_in', 'in_progress'])
        ->and(WorkOrderStatus::INVOICED->isEditable())->toBeFalse()
        ->and(WorkOrderStatus::BOOKED->isEditable())->toBeTrue();
});

test('lookup keys are normalised and detected', function (): void {
    expect(LookupKey::from('ti 123.456')->value)->toBe('TI123456')
        ->and(LookupKey::from('ti 123456')->type->value)->toBe('plate')
        ->and(LookupKey::from('ti 123456')->country?->value)->toBe('CH')
        ->and(LookupKey::from('fz 123 ab')->country?->value)->toBe('IT')
        ->and(LookupKey::from('WVWZZZCDZMW123456')->type->value)->toBe('vin')
        ->and(LookupKey::from('1234')->type->value)->toBe('type_approval')
        ->and(LookupKey::from('TI 123456')->cacheKey())->toBe('plate:TI123456');
});

test('the invoice arithmetic rounds half up per line', function (): void {
    expect(InvoiceCalculator::round('1.005'))->toBe('1.01')
        ->and(InvoiceCalculator::round('0.0049'))->toBe('0.00')
        ->and(InvoiceCalculator::net('4', '2.87'))->toBe('11.48')
        ->and(InvoiceCalculator::vat('11.48', '22.00'))->toBe('2.53');

    $totals = InvoiceCalculator::totals([
        ['quantity' => '0.75', 'unit_price' => '140.00', 'vat_rate' => '8.10'],
        ['quantity' => '4', 'unit_price' => '3.00', 'vat_rate' => '8.10'],
    ]);

    expect($totals['net'])->toBe('117.00')->and($totals['vat'])->toBe('9.48')->and($totals['gross'])->toBe('126.48');
});
