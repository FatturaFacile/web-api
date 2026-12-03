<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingEngine;
use Modules\SupplierPortal\ValueObjects\KpiResult;
use Modules\SupplierPortal\ValueObjects\RatingProfile;

/**
 * @param  array<string, ?string>  $values  KPI value by KPI key
 * @return list<KpiResult>
 */
function vrResults(array $values): array
{
    return array_map(static fn (VendorRatingKpi $kpi): KpiResult => new KpiResult($kpi, $values[$kpi->value] ?? null, ['marker' => 1]), VendorRatingKpi::cases());
}

it('weights the four KPIs with the profile when all have data', function (): void {
    [$score, $kpis] = app(VendorRatingEngine::class)->combine(vrResults(['delivery' => '100', 'quality' => '80', 'price' => '60', 'compliance' => '50']), RatingProfile::defaults());

    // (100*40 + 80*30 + 60*15 + 50*15) / 100
    expect($score?->value)->toBe('80.50')
        ->and(array_keys($kpis))->toBe(VendorRatingKpi::values())
        ->and($kpis['delivery']['effective_weight'])->toBe('40.00')
        ->and($kpis['delivery']['data_available'])->toBeTrue();
});

it('excludes a KPI without data and renormalises the weights', function (): void {
    [$score, $kpis] = app(VendorRatingEngine::class)->combine(vrResults(['delivery' => '90', 'quality' => null, 'price' => null, 'compliance' => '100']), RatingProfile::defaults());

    // (90*40 + 100*15) / 55
    expect($score?->value)->toBe('92.73')
        ->and($kpis['quality']['data_available'])->toBeFalse()
        ->and($kpis['quality']['value'])->toBeNull()
        ->and($kpis['quality']['effective_weight'])->toBeNull()
        ->and($kpis['quality']['weight'])->toBe('30.00')
        ->and($kpis['delivery']['effective_weight'])->toBe('72.73')
        ->and($kpis['compliance']['effective_weight'])->toBe('27.27')
        ->and($kpis['delivery']['sample'])->toBe(['marker' => 1]);
});

it('has no score when no KPI has data', function (): void {
    [$score, $kpis] = app(VendorRatingEngine::class)->combine(vrResults([]), RatingProfile::defaults());

    expect($score)->toBeNull()
        ->and(array_filter($kpis, static fn (array $kpi): bool => $kpi['data_available']))->toBe([]);
});

it('uses the weights of a custom profile', function (): void {
    $profile = new RatingProfile(['delivery' => '10.00', 'quality' => '10.00', 'price' => '10.00', 'compliance' => '70.00'], '85.00', '70.00', '50.00', 12);

    [$score] = app(VendorRatingEngine::class)->combine(vrResults(['delivery' => '0', 'quality' => '0', 'price' => '0', 'compliance' => '100']), $profile);

    expect($score?->value)->toBe('70.00');
});

it('has no score when the only KPIs with data have a zero weight', function (): void {
    $profile = new RatingProfile(['delivery' => '0.00', 'quality' => '0.00', 'price' => '50.00', 'compliance' => '50.00'], '85.00', '70.00', '50.00', 12);

    [$score, $kpis] = app(VendorRatingEngine::class)->combine(vrResults(['delivery' => '100', 'quality' => '100']), $profile);

    expect($score)->toBeNull()
        ->and($kpis['delivery']['data_available'])->toBeTrue()
        ->and($kpis['delivery']['effective_weight'])->toBeNull();
});

it('computes a rolling window ending on the as-of date', function (): void {
    $window = VendorRatingEngine::window(RatingProfile::defaults(), CarbonImmutable::parse('2028-06-15 10:00:00'));

    expect($window)->toBe(['from' => '2027-06-16', 'to' => '2028-06-15']);
});
