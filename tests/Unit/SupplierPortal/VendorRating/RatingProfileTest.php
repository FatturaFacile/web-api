<?php

declare(strict_types=1);

use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Enums\VendorRatingTier;
use Modules\SupplierPortal\ValueObjects\RatingProfile;
use Modules\SupplierPortal\ValueObjects\Score;

it('has default weights that add up to 100 and the documented thresholds', function (): void {
    $profile = RatingProfile::defaults();

    expect(array_sum(array_map('floatval', $profile->weights)))->toBe(100.0)
        ->and(array_keys($profile->weights))->toBe(VendorRatingKpi::values())
        ->and([$profile->thresholdA, $profile->thresholdB, $profile->thresholdC])->toBe(['85.00', '70.00', '50.00'])
        ->and($profile->windowMonths)->toBe(12)
        ->and(RatingProfile::violations($profile->weights, $profile->thresholdA, $profile->thresholdB, $profile->thresholdC, $profile->windowMonths))->toBe([]);
});

it('classifies the score into tiers at their exact boundaries', function (string $score, VendorRatingTier $tier): void {
    expect(RatingProfile::defaults()->tierFor(Score::of($score)))->toBe($tier);
})->with([
    ['100', VendorRatingTier::A],
    ['85', VendorRatingTier::A],
    ['84.99', VendorRatingTier::B],
    ['70', VendorRatingTier::B],
    ['69.99', VendorRatingTier::C],
    ['50', VendorRatingTier::C],
    ['49.99', VendorRatingTier::Blocked],
    ['0', VendorRatingTier::Blocked],
]);

it('follows custom thresholds', function (): void {
    $profile = new RatingProfile(RatingProfile::DefaultWeights, '90.00', '75.00', '60.00', 12);

    expect($profile->tierFor(Score::of('89.99')))->toBe(VendorRatingTier::B)
        ->and($profile->tierFor(Score::of('74.99')))->toBe(VendorRatingTier::C)
        ->and($profile->tierFor(Score::of('59.99')))->toBe(VendorRatingTier::Blocked);
});

it('clamps and rounds scores to two decimals between 0 and 100', function (): void {
    expect(Score::of('104.5')->value)->toBe('100.00')
        ->and(Score::of('-3')->value)->toBe('0.00')
        ->and(Score::of('84.994')->value)->toBe('84.99')
        ->and(Score::of('84.995')->value)->toBe('85.00');
});

it('refuses weights that do not add up to 100', function (): void {
    $weights = ['delivery' => '40.00', 'quality' => '30.00', 'price' => '15.00', 'compliance' => '10.00'];

    expect(RatingProfile::violations($weights, '85', '70', '50', 12))->toBe(['weights_must_sum_to_100']);
});

it('refuses a weight outside 0 to 100', function (): void {
    $weights = ['delivery' => '120.00', 'quality' => '-20.00', 'price' => '0.00', 'compliance' => '0.00'];

    expect(RatingProfile::violations($weights, '85', '70', '50', 12))->toBe(['weight_out_of_range']);
});

it('refuses thresholds that do not descend', function (string $a, string $b, string $c): void {
    expect(RatingProfile::violations(RatingProfile::DefaultWeights, $a, $b, $c, 12))->toBe(['thresholds_must_descend']);
})->with([
    'equal a and b' => ['70', '70', '50'],
    'b below c' => ['85', '40', '50'],
    'c at zero' => ['85', '70', '0'],
    'a above 100' => ['101', '70', '50'],
]);

it('refuses a window outside 1 to 60 months', function (int $months): void {
    expect(RatingProfile::violations(RatingProfile::DefaultWeights, '85', '70', '50', $months))->toBe(['window_out_of_range']);
})->with([0, 61]);

it('ranks the tiers from best to worst', function (): void {
    expect(VendorRatingTier::A->rank())->toBeGreaterThan(VendorRatingTier::B->rank())
        ->and(VendorRatingTier::B->rank())->toBeGreaterThan(VendorRatingTier::C->rank())
        ->and(VendorRatingTier::C->rank())->toBeGreaterThan(VendorRatingTier::Blocked->rank());
});
