<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\SupplierMaster\Models\RatingSettings;

/**
 * Reads and updates the rating and purchase order block settings of the active company; the defaults are created on
 * first use.
 */
final readonly class RatingSettingsService
{
    public function __construct(private SupplierMasterAudit $audit) {}

    public function current(): RatingSettings
    {
        return RatingSettings::query()->firstOrCreate([], ['alert_days' => RatingSettings::DefaultAlertDays]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws ProcurementRuleViolation when the weights do not sum to 100 or the tiers are not descending
     */
    public function update(array $data): RatingSettings
    {
        $settings = $this->current();
        $before = $settings->only(array_keys($data));
        $merged = array_merge($settings->only(['weight_otif', 'weight_quality', 'weight_price', 'weight_compliance', 'tier_a_threshold', 'tier_b_threshold', 'tier_c_threshold']), $data);

        $sum = (int) $merged['weight_otif'] + (int) $merged['weight_quality'] + (int) $merged['weight_price'] + (int) $merged['weight_compliance'];

        if ($sum !== 100) {
            throw new ProcurementRuleViolation('The rating weights must sum to 100.', 'weight_otif');
        }

        if (! ((int) $merged['tier_a_threshold'] > (int) $merged['tier_b_threshold'] && (int) $merged['tier_b_threshold'] > (int) $merged['tier_c_threshold'])) {
            throw new ProcurementRuleViolation('The tier thresholds must be descending (A > B > C).', 'tier_a_threshold');
        }

        if (isset($data['alert_days'])) {
            $days = array_values(array_unique(array_map('intval', (array) $data['alert_days'])));
            rsort($days);
            $data['alert_days'] = $days;
        }

        $settings->update($data);
        $this->audit->record('SUPPLIER_RATING_SETTINGS_UPDATED', $settings, $before, $settings->only(array_keys($data)));

        return $settings->refresh();
    }

    /**
     * @return array{otif: int, quality: int, price: int, compliance: int}
     */
    public function weights(RatingSettings $settings): array
    {
        return [
            'otif' => $settings->weight_otif,
            'quality' => $settings->weight_quality,
            'price' => $settings->weight_price,
            'compliance' => $settings->weight_compliance,
        ];
    }
}
