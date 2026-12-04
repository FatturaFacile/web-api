<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierMaster\Models\RatingSettings;

/**
 * @property RatingSettings $resource
 */
final class RatingSettingsResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $settings = $this->resource;

        return [
            'weight_otif' => $settings->weight_otif,
            'weight_quality' => $settings->weight_quality,
            'weight_price' => $settings->weight_price,
            'weight_compliance' => $settings->weight_compliance,
            'minimum_score' => (float) $settings->minimum_score,
            'tier_a_threshold' => $settings->tier_a_threshold,
            'tier_b_threshold' => $settings->tier_b_threshold,
            'tier_c_threshold' => $settings->tier_c_threshold,
            'block_mode_create' => $settings->block_mode_create,
            'block_mode_approve' => $settings->block_mode_approve,
            'block_mode_issue' => $settings->block_mode_issue,
            'block_mode_payment' => $settings->block_mode_payment,
            'block_on_certifications' => $settings->block_on_certifications,
            'block_on_rating' => $settings->block_on_rating,
            'block_on_status' => $settings->block_on_status,
            'alert_days' => $settings->alertDays(),
            'otif_tolerance_days' => $settings->otif_tolerance_days,
            'otif_tolerance_percent' => (float) $settings->otif_tolerance_percent,
            'evaluation_months' => $settings->evaluation_months,
        ];
    }
}
