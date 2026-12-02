<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\ValueObjects\RatingProfile;

/**
 * Vendor rating weighting profile of a company: KPI weights (they add up to 100), the lower bounds of tiers A, B and C and
 * the length of the rolling window. One row per company.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $weight_delivery
 * @property string $weight_quality
 * @property string $weight_price
 * @property string $weight_compliance
 * @property string $threshold_a
 * @property string $threshold_b
 * @property string $threshold_c
 * @property int $window_months
 * @property string|null $updated_by
 */
final class VendorRatingProfile extends BaseEnterpriseModel
{
    protected $table = 'sp_vendor_rating_profiles';

    protected function casts(): array
    {
        return [
            'weight_delivery' => 'decimal:2',
            'weight_quality' => 'decimal:2',
            'weight_price' => 'decimal:2',
            'weight_compliance' => 'decimal:2',
            'threshold_a' => 'decimal:2',
            'threshold_b' => 'decimal:2',
            'threshold_c' => 'decimal:2',
            'window_months' => 'integer',
        ];
    }

    public function toValueObject(): RatingProfile
    {
        $weights = [];

        foreach (VendorRatingKpi::cases() as $kpi) {
            $weights[$kpi->value] = (string) $this->getAttribute($kpi->weightColumn());
        }

        return new RatingProfile($weights, (string) $this->threshold_a, (string) $this->threshold_b, (string) $this->threshold_c, (int) $this->window_months);
    }
}
