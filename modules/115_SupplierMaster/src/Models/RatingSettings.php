<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\SupplierMaster\Domain\Enums\BlockMode;

/**
 * Rating weights, tiers, purchase order block policy and certification alert days of a company.
 *
 * @property int $weight_otif
 * @property int $weight_quality
 * @property int $weight_price
 * @property int $weight_compliance
 * @property string $minimum_score
 * @property int $tier_a_threshold
 * @property int $tier_b_threshold
 * @property int $tier_c_threshold
 * @property list<int>|null $alert_days
 * @property int $otif_tolerance_days
 * @property string $otif_tolerance_percent
 * @property int $evaluation_months
 */
final class RatingSettings extends BaseEnterpriseModel
{
    /** @var list<int> */
    public const array DefaultAlertDays = [30, 15, 0];

    protected $table = 'supplier_rating_settings';

    protected function casts(): array
    {
        return [
            'weight_otif' => 'integer',
            'weight_quality' => 'integer',
            'weight_price' => 'integer',
            'weight_compliance' => 'integer',
            'minimum_score' => 'decimal:2',
            'tier_a_threshold' => 'integer',
            'tier_b_threshold' => 'integer',
            'tier_c_threshold' => 'integer',
            'block_on_certifications' => 'boolean',
            'block_on_rating' => 'boolean',
            'block_on_status' => 'boolean',
            'alert_days' => 'array',
            'otif_tolerance_days' => 'integer',
            'otif_tolerance_percent' => 'decimal:2',
            'evaluation_months' => 'integer',
        ];
    }

    /**
     * @return list<int>
     */
    public function alertDays(): array
    {
        $days = $this->alert_days;

        return is_array($days) && $days !== [] ? array_map('intval', $days) : self::DefaultAlertDays;
    }

    public function modeFor(string $stage): BlockMode
    {
        return BlockMode::from((string) match ($stage) {
            'create' => $this->block_mode_create,
            'approve' => $this->block_mode_approve,
            'payment' => $this->block_mode_payment,
            default => $this->block_mode_issue,
        });
    }
}
