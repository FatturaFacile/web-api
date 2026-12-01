<?php

declare(strict_types=1);

use Modules\MultiBranch\Domain\Enums\SurchargeType;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\ChronologicalContinuityPolicy;
use Modules\MultiBranch\Domain\Services\GeoPriceCalculator;
use Modules\MultiBranch\Domain\Services\GeoZoneMatcher;
use Modules\MultiBranch\Domain\Services\SequencePatternRenderer;
use Modules\MultiBranch\Domain\ValueObjects\ResolvedPrice;

/**
 * @param  list<array{up_to_kg: float|int|string|null, amount: float|int|string}>  $tiers
 */
function mbPrice(?float $override, ?float $base, float $markup = 0.0, SurchargeType $type = SurchargeType::Fixed, float $surcharge = 0.0, float $quantity = 1.0, float $weight = 0.0, array $tiers = []): ResolvedPrice
{
    return GeoPriceCalculator::compute('list-1', 'TI', 'CHF', $override, $base, $markup, $type, $surcharge, $tiers, $quantity, $weight);
}

test('the base price is raised by the regional markup and lowered by a discount', function (): void {
    expect(mbPrice(null, 100.0, 5.0)->unitPrice)->toBe(105.0)
        ->and(mbPrice(null, 100.0, -3.5)->unitPrice)->toBe(96.5)
        ->and(mbPrice(null, 80.0, 0.0)->unitPrice)->toBe(80.0)
        ->and(mbPrice(null, 100.0, 5.0)->source)->toBe(ResolvedPrice::SOURCE_BASE_PRICE_LIST);
});

test('a specific item price wins over the base price and ignores the markup', function (): void {
    $price = mbPrice(90.0, 100.0, 5.0);

    expect($price->unitPrice)->toBe(90.0)
        ->and($price->markupPct)->toBe(0.0)
        ->and($price->source)->toBe(ResolvedPrice::SOURCE_ITEM_OVERRIDE);
});

test('the transport surcharge is fixed, a percentage of the line or per weight tier', function (): void {
    expect(mbPrice(null, 100.0, 0.0, SurchargeType::Fixed, 12.5, 2.0)->transportSurcharge)->toBe(12.5)
        ->and(mbPrice(null, 100.0, 0.0, SurchargeType::Percentage, 4.0, 2.0)->transportSurcharge)->toBe(8.0)
        ->and(mbPrice(null, 100.0, 0.0, SurchargeType::Percentage, 4.0, 2.0)->lineTotal)->toBe(208.0);

    $tiers = [['up_to_kg' => 5, 'amount' => 8], ['up_to_kg' => 20, 'amount' => 15], ['up_to_kg' => null, 'amount' => 40]];

    expect(mbPrice(null, 10.0, 0.0, SurchargeType::PerWeightTier, 0.0, 1.0, 3.0, $tiers)->transportSurcharge)->toBe(8.0)
        ->and(mbPrice(null, 10.0, 0.0, SurchargeType::PerWeightTier, 0.0, 1.0, 5.0, $tiers)->transportSurcharge)->toBe(8.0)
        ->and(mbPrice(null, 10.0, 0.0, SurchargeType::PerWeightTier, 0.0, 1.0, 12.0, $tiers)->transportSurcharge)->toBe(15.0)
        ->and(mbPrice(null, 10.0, 0.0, SurchargeType::PerWeightTier, 0.0, 1.0, 500.0, $tiers)->transportSurcharge)->toBe(40.0)
        ->and(mbPrice(null, 10.0, 0.0, SurchargeType::PerWeightTier, 0.0, 1.0, 5.0, [])->transportSurcharge)->toBe(0.0);
});

test('without a price or with a wrong quantity the calculation is refused', function (): void {
    expect(fn () => mbPrice(null, null))->toThrow(MultiBranchRuleViolation::class)
        ->and(fn () => mbPrice(null, 10.0, 0.0, SurchargeType::Fixed, 0.0, 0.0))->toThrow(MultiBranchRuleViolation::class);
});

test('the line total is the line subtotal plus the surcharge', function (): void {
    $price = mbPrice(null, 19.99, 2.0, SurchargeType::Fixed, 7.0, 3.0);

    expect($price->unitPrice)->toBe(20.3898)
        ->and($price->lineSubtotal)->toBe(61.17)
        ->and($price->lineTotal)->toBe(68.17);
});

test('a zone matches by branch, canton, province, region or country and ranks by specificity', function (): void {
    $destination = ['country' => 'CH', 'canton' => 'ti', 'region' => null, 'province' => null, 'branch_id' => 'b-1'];

    expect(GeoZoneMatcher::specificity(null, $destination))->toBe(0)
        ->and(GeoZoneMatcher::specificity([], $destination))->toBe(0)
        ->and(GeoZoneMatcher::specificity(['countries' => ['CH']], $destination))->toBe(1)
        ->and(GeoZoneMatcher::specificity(['cantons' => ['TI', 'GR']], $destination))->toBe(3)
        ->and(GeoZoneMatcher::specificity(['branch_ids' => ['b-1']], $destination))->toBe(4)
        ->and(GeoZoneMatcher::specificity(['cantons' => ['ZH']], $destination))->toBeNull()
        ->and(GeoZoneMatcher::specificity(['provinces' => ['MI']], ['country' => 'IT', 'province' => 'mi']))->toBe(3)
        ->and(GeoZoneMatcher::specificity(['regions' => ['Lombardia']], ['country' => 'IT', 'region' => 'LOMBARDIA']))->toBe(2)
        ->and(GeoZoneMatcher::specificity(['countries' => ['IT'], 'branch_ids' => ['b-9']], ['country' => 'IT', 'branch_id' => 'b-1']))->toBe(1);
});

test('the zones are normalised: upper case codes, no blanks, no duplicates', function (): void {
    expect(GeoZoneMatcher::normalize(['cantons' => ['ti', 'TI', ' zh ', ''], 'countries' => ['ch']]))
        ->toBe(['countries' => ['CH'], 'cantons' => ['TI', 'ZH'], 'regions' => [], 'provinces' => [], 'branch_ids' => []]);
});

test('the prefix pattern renders the year, the branch, the activity and the padded number', function (): void {
    expect(SequencePatternRenderer::render('{{Year}}/{{BranchCode}}/', 2026, 'MI', null, 54, 4))->toBe('2026/MI/0054')
        ->and(SequencePatternRenderer::render('{{Year}}/{{ActivityCode}}/{{BranchCode}}/', 2026, 'MI', 'ATT-B', 1, 3))->toBe('2026/ATT-B/MI/001')
        ->and(SequencePatternRenderer::render('FT-{{Seq}}/{{Year}}', 2026, 'MI', null, 7, 5))->toBe('FT-00007/2026')
        ->and(SequencePatternRenderer::render('{{BranchCode}}-', 2026, 'TI-LUG', null, 12345, 4))->toBe('TI-LUG-12345');
});

test('an unknown token or a missing activity code is refused', function (): void {
    expect(SequencePatternRenderer::unknownTokens('{{Year}}/{{Foo}}/{{Bar}}'))->toBe(['{{Foo}}', '{{Bar}}'])
        ->and(fn () => SequencePatternRenderer::render('{{Foo}}', 2026, 'MI', null, 1, 4))->toThrow(MultiBranchRuleViolation::class)
        ->and(fn () => SequencePatternRenderer::render('{{ActivityCode}}/', 2026, 'MI', null, 1, 4))->toThrow(MultiBranchRuleViolation::class);
});

test('the chronological policy refuses an earlier date only while the strict lock is on', function (): void {
    expect(fn () => ChronologicalContinuityPolicy::assert(true, '2026-05-20', '2026-05-19', '2026/MI/0054', 2026))->toThrow(MultiBranchRuleViolation::class);

    ChronologicalContinuityPolicy::assert(true, '2026-05-20', '2026-05-20', '2026/MI/0054', 2026);
    ChronologicalContinuityPolicy::assert(true, null, '2026-01-01', '-', 2026);
    ChronologicalContinuityPolicy::assert(false, '2026-05-20', '2026-05-19', '2026/MI/0054', 2026);

    expect(fn () => ChronologicalContinuityPolicy::assert(false, null, '2025-12-31', '-', 2026))->toThrow(MultiBranchRuleViolation::class);
});
