<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierPerformanceService;
use Modules\SupplierPortal\Services\VendorRating\Kpi\ComplianceKpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\IncomingQualityKpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\KpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\OtifDeliveryKpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\PriceCompetitivenessKpiCalculator;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;
use Tests\Support\VendorRatingFixtures;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2028-06-15 10:00:00');
    $this->tenant = VendorRatingFixtures::tenant();
    $this->supplier = VendorRatingFixtures::supplier($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * Runs a calculator over the 12 months window ending on the (travelled) current day.
 */
function vrCalculate(KpiCalculator $calculator, Supplier $supplier): KpiResult
{
    $tenant = Tenant::query()->findOrFail($supplier->tenant_id);

    return VendorRatingFixtures::in($tenant, static function () use ($calculator, $supplier): KpiResult {
        $context = new KpiContext(
            (string) $supplier->tenant_id,
            $supplier,
            '2027-06-16',
            '2028-06-15',
            '2028-06-15',
            app(SupplierPerformanceService::class)->metrics($supplier, '2027-06-16', '2028-06-15'),
        );

        return $calculator->calculate($context);
    });
}

it('rates delivery as on time and in full against the promised date and quantity', function (): void {
    $order = VendorRatingFixtures::order($this->tenant, $this->supplier, [
        ['quantity' => 10, 'due' => '2028-05-01'],
        ['quantity' => 10, 'due' => '2028-05-01'],
        ['quantity' => 10, 'due' => '2028-05-01'],
        ['quantity' => 10, 'due' => '2028-07-01'],
    ]);

    VendorRatingFixtures::receive($this->tenant, $order, [1 => 10], '2028-04-28');
    VendorRatingFixtures::receive($this->tenant, $order, [2 => 10], '2028-05-05');
    VendorRatingFixtures::receive($this->tenant, $order, [3 => 6], '2028-04-30');

    $result = vrCalculate(app(OtifDeliveryKpiCalculator::class), $this->supplier);

    // Line 1 on time and in full, line 2 late, line 3 short, line 4 not yet due.
    expect($result->value)->toBe('33.33')
        ->and($result->hasData())->toBeTrue()
        ->and($result->sample)->toBe(['lines' => 3, 'on_time_lines' => 2, 'in_full_lines' => 2, 'otif_lines' => 1, 'late_or_short_lines' => 2]);
});

it('counts a due line with nothing received as late and short', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-06-01']]);

    $result = vrCalculate(app(OtifDeliveryKpiCalculator::class), $this->supplier);

    expect($result->value)->toBe('0.00')->and($result->sample['lines'])->toBe(1)->and($result->sample['otif_lines'])->toBe(0);
});

it('judges the delivery against the date and quantity confirmed by the supplier', function (): void {
    $order = VendorRatingFixtures::order($this->tenant, $this->supplier, [
        ['quantity' => 10, 'due' => '2028-04-01', 'confirmed_due' => '2028-05-10', 'quantity_confirmed' => 8],
    ]);

    VendorRatingFixtures::receive($this->tenant, $order, [1 => 8], '2028-05-09');

    expect(vrCalculate(app(OtifDeliveryKpiCalculator::class), $this->supplier)->value)->toBe('100.00');
});

it('leaves delivery out when no order line is due in the window', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-09-01']]);

    $result = vrCalculate(app(OtifDeliveryKpiCalculator::class), $this->supplier);

    expect($result->value)->toBeNull()->and($result->hasData())->toBeFalse()->and($result->sample['lines'])->toBe(0);
});

it('ignores draft and cancelled orders and the orders of other suppliers for delivery', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-05-01']], ['status' => 'cancelled']);
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-05-01']], ['status' => 'draft']);
    VendorRatingFixtures::order($this->tenant, VendorRatingFixtures::supplier($this->tenant), [['quantity' => 10, 'due' => '2028-05-01']]);

    expect(vrCalculate(app(OtifDeliveryKpiCalculator::class), $this->supplier)->value)->toBeNull();
});

it('rates incoming quality from the accepted share of the received goods', function (): void {
    $order = VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 200, 'due' => '2028-05-01']]);

    VendorRatingFixtures::receive($this->tenant, $order, [1 => ['received' => 100, 'accepted' => 100, 'rejected' => 0]], '2028-04-20');
    VendorRatingFixtures::receive($this->tenant, $order, [1 => ['received' => 100, 'accepted' => 80, 'rejected' => 20]], '2028-04-25');

    $result = vrCalculate(app(IncomingQualityKpiCalculator::class), $this->supplier);

    expect($result->value)->toBe('90.00')
        ->and($result->sample['receipt_lines'])->toBe(2)
        ->and($result->sample['rejected_lines'])->toBe(1)
        ->and($result->sample['rejected_lines_percent'])->toBe('50.00')
        ->and($result->sample['ncr_count'])->toBe(0);
});

it('lowers the quality by the non-conformity reports, less once closed', function (): void {
    $order = VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 100, 'due' => '2028-05-01']]);
    VendorRatingFixtures::receive($this->tenant, $order, [1 => 100], '2028-04-20');

    VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'major', 'open', '2028-05-01');
    VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'minor', 'closed', '2028-05-02');
    // Cancelled reports, reports of other sources and reports outside the window do not count.
    VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'critical', 'cancelled', '2028-05-03');
    VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'critical', 'open', '2028-05-04', ['source' => 'internal']);
    VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'critical', 'open', '2026-01-01');

    $result = vrCalculate(app(IncomingQualityKpiCalculator::class), $this->supplier);

    // 100 accepted, minus 5 (open major) and 1 (closed minor, half of 2).
    expect($result->value)->toBe('94.00')
        ->and($result->sample['ncr_count'])->toBe(2)
        ->and($result->sample['ncr_open'])->toBe(1)
        ->and($result->sample['ncr_penalty'])->toBe('6.00');
});

it('caps the non-conformity penalty and never goes below zero', function (): void {
    for ($i = 0; $i < 5; $i++) {
        VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'critical', 'open', '2028-05-0'.($i + 1));
    }

    $result = vrCalculate(app(IncomingQualityKpiCalculator::class), $this->supplier);

    // No receipt: starts from 100, 5 x 15 = 75 capped to 50.
    expect($result->value)->toBe('50.00')->and($result->sample['ncr_penalty'])->toBe('50.00');
});

it('leaves quality out without receipts and reports', function (): void {
    expect(vrCalculate(app(IncomingQualityKpiCalculator::class), $this->supplier)->value)->toBeNull();
});

it('rates the price from the order against the price list', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'price' => '12.00', 'list' => '10.00', 'due' => '2028-05-01']]);

    $result = vrCalculate(app(PriceCompetitivenessKpiCalculator::class), $this->supplier);

    // 100 at list over 120 ordered.
    expect($result->value)->toBe('83.33')->and($result->sample['quoted_price_score'])->toBe('83.33')->and($result->sample['invoice_lines'])->toBe(0);
});

it('caps the price score at 100 when the order is below the price list', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'price' => '8.00', 'list' => '10.00', 'due' => '2028-05-01']]);

    expect(vrCalculate(app(PriceCompetitivenessKpiCalculator::class), $this->supplier)->value)->toBe('100.00');
});

it('lowers the price score by the invoiced overspend against the order', function (): void {
    VendorRatingFixtures::matchLine($this->tenant, $this->supplier, '10.00', '11.00', '10');
    VendorRatingFixtures::matchLine($this->tenant, $this->supplier, '10.00', '10.00', '10');

    $result = vrCalculate(app(PriceCompetitivenessKpiCalculator::class), $this->supplier);

    // Overspend 10 on an ordered value of 200: 5%.
    expect($result->value)->toBe('95.00')->and($result->sample['invoice_lines'])->toBe(2)->and($result->sample['invoiced_price_score'])->toBe('95.00')->and($result->sample['quoted_price_score'])->toBeNull();
});

it('averages the quoted and the invoiced price scores', function (): void {
    VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'price' => '12.00', 'list' => '10.00', 'due' => '2028-05-01']]);
    VendorRatingFixtures::matchLine($this->tenant, $this->supplier, '10.00', '11.00', '10');

    // (83.33 + 90.00) / 2
    expect(vrCalculate(app(PriceCompetitivenessKpiCalculator::class), $this->supplier)->value)->toBe('86.67');
});

it('does not count an invoice paid below the order as overspend', function (): void {
    VendorRatingFixtures::matchLine($this->tenant, $this->supplier, '10.00', '9.00', '10');

    expect(vrCalculate(app(PriceCompetitivenessKpiCalculator::class), $this->supplier)->value)->toBe('100.00');
});

it('leaves price out without priced orders and matched invoices', function (): void {
    expect(vrCalculate(app(PriceCompetitivenessKpiCalculator::class), $this->supplier)->value)->toBeNull();
});

it('reads the compliance completeness from the dossier interface', function (): void {
    VendorRatingFixtures::bindCompliance('75.00', [['requirement_id' => (string) Str::uuid(), 'code' => 'DURC', 'reason' => 'expired']]);

    $result = vrCalculate(app(ComplianceKpiCalculator::class), $this->supplier);

    expect($result->value)->toBe('75.00')->and($result->sample)->toBe(['completeness_percent' => '75.00', 'blocking_issues' => 1]);
});

it('leaves compliance out when no document is required', function (): void {
    VendorRatingFixtures::bindCompliance(null);

    $result = vrCalculate(app(ComplianceKpiCalculator::class), $this->supplier);

    expect($result->value)->toBeNull()->and($result->hasData())->toBeFalse();
});
