<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Illuminate\Support\Facades\DB;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Exceptions\VendorRatingException;
use Modules\SupplierPortal\Models\VendorRatingProfile;
use Modules\SupplierPortal\Services\SupplierPortalLedger;
use Modules\SupplierPortal\ValueObjects\RatingProfile;

/**
 * The weighting and threshold profile of the vendor rating of a company: created with the defaults (40/30/15/15, tiers at
 * 85, 70 and 50, window of 12 months) the first time it is needed, validated on every change.
 */
final readonly class VendorRatingProfileService
{
    public function __construct(private SupplierPortalLedger $ledger) {}

    /**
     * The profile in force; the defaults when the company never saved one (nothing is written).
     */
    public function forTenant(string $tenantId): RatingProfile
    {
        $profile = VendorRatingProfile::query()->where('tenant_id', $tenantId)->first();

        return $profile?->toValueObject() ?? RatingProfile::defaults();
    }

    /**
     * Seeds the default profile of the company when it has none and returns the stored profile.
     */
    public function ensureDefault(string $tenantId): VendorRatingProfile
    {
        $existing = VendorRatingProfile::query()->where('tenant_id', $tenantId)->first();

        if ($existing !== null) {
            return $existing;
        }

        $defaults = RatingProfile::defaults();

        return VendorRatingProfile::query()->create([
            'tenant_id' => $tenantId,
            ...$this->attributes($defaults->weights, $defaults->thresholdA, $defaults->thresholdB, $defaults->thresholdC, $defaults->windowMonths),
        ]);
    }

    /**
     * @param  array{weights: array<string, string|int|float>, thresholds: array{a: string|int|float, b: string|int|float, c: string|int|float}, window_months?: int|null}  $data
     */
    public function update(string $tenantId, array $data, ?string $userId): VendorRatingProfile
    {
        $current = $this->forTenant($tenantId);
        $weights = [];

        foreach (VendorRatingKpi::cases() as $kpi) {
            $weights[$kpi->value] = Decimal::of($data['weights'][$kpi->value] ?? $current->weight($kpi), 2);
        }

        $a = Decimal::of($data['thresholds']['a'], 2);
        $b = Decimal::of($data['thresholds']['b'], 2);
        $c = Decimal::of($data['thresholds']['c'], 2);
        $window = (int) ($data['window_months'] ?? $current->windowMonths);

        $violations = RatingProfile::violations($weights, $a, $b, $c, $window);

        if ($violations !== []) {
            throw new VendorRatingException($violations[0], 422, $violations);
        }

        return DB::transaction(function () use ($tenantId, $weights, $a, $b, $c, $window, $userId): VendorRatingProfile {
            $profile = $this->ensureDefault($tenantId);
            $profile->fill([...$this->attributes($weights, $a, $b, $c, $window), 'updated_by' => $userId])->save();

            $this->ledger->record('VENDOR_RATING_PROFILE_UPDATED', $profile, ['weights' => $weights, 'thresholds' => ['a' => $a, 'b' => $b, 'c' => $c], 'window_months' => $window]);

            return $profile->refresh();
        });
    }

    /**
     * @param  array<string, string>  $weights
     * @return array<string, string|int>
     */
    private function attributes(array $weights, string $a, string $b, string $c, int $window): array
    {
        $attributes = ['threshold_a' => $a, 'threshold_b' => $b, 'threshold_c' => $c, 'window_months' => $window];

        foreach (VendorRatingKpi::cases() as $kpi) {
            $attributes[$kpi->weightColumn()] = $weights[$kpi->value];
        }

        return $attributes;
    }
}
