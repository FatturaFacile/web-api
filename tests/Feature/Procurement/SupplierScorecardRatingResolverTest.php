<?php

declare(strict_types=1);

use App\Infrastructure\Procurement\Rfq\Services\SupplierScorecardRatingResolver;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Procurement\Models\Supplier;

require_once __DIR__.'/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = procTenant('Rating Fornitori');
    $this->admin = procMember($this->tenant, 'admin');
    procActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('the score written by the vendor rating wins over the letter grade', function (): void {
    $id = procSupplier('Fornitore Valutato');
    Supplier::query()->whereKey($id)->update(['rating' => 'A', 'rating_score' => 91.25]);

    expect(app(SupplierScorecardRatingResolver::class)->resolveRating($id))->toBe(91.25);
});

test('two suppliers of the same tier keep their own score instead of one flat value', function (): void {
    $first = procSupplier('Fornitore Uno');
    $second = procSupplier('Fornitore Due');
    Supplier::query()->whereKey($first)->update(['rating' => 'B', 'rating_score' => 76.0]);
    Supplier::query()->whereKey($second)->update(['rating' => 'B', 'rating_score' => 88.5]);

    $ratings = app(SupplierScorecardRatingResolver::class)->resolveRatings([$first, $second]);

    expect($ratings[$first])->toBe(76.0)->and($ratings[$second])->toBe(88.5);
});

test('a supplier with a letter grade only gets the midpoint of the band of its tier', function (): void {
    $resolver = app(SupplierScorecardRatingResolver::class);
    $ids = [];

    foreach (['A', 'B', 'C', 'D'] as $tier) {
        $ids[$tier] = procSupplier('Fornitore '.$tier);
        Supplier::query()->whereKey($ids[$tier])->update(['rating' => $tier, 'rating_score' => null]);
    }

    $ratings = $resolver->resolveRatings(array_values($ids));

    expect($ratings[$ids['A']])->toBe(95.0)
        ->and($ratings[$ids['B']])->toBe(82.5)
        ->and($ratings[$ids['C']])->toBe(67.5)
        ->and($ratings[$ids['D']])->toBe(30.0)
        ->and($ratings[$ids['A']])->toBeGreaterThan($ratings[$ids['B']])
        ->and($ratings[$ids['B']])->toBeGreaterThan($ratings[$ids['C']])
        ->and($ratings[$ids['C']])->toBeGreaterThan($ratings[$ids['D']]);
});

test('a supplier without any score or grade falls back to the neutral rating', function (): void {
    $id = procSupplier('Fornitore Neutro');
    Supplier::query()->whereKey($id)->update(['rating' => '', 'rating_score' => null]);

    expect(app(SupplierScorecardRatingResolver::class)->resolveRating($id))->toBe(75.0);
});
