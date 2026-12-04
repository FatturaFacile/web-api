<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollectionRemittances\Domain\Enums\TrafficLight;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator;
use Modules\CollectionRemittances\Models\BankCreditLine;

/**
 * @mixin BankCreditLine
 */
final class CreditLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $percentage = AdvanceCalculator::utilizationPercentage((string) $this->utilized_amount, (string) $this->granted_limit_amount);

        return [
            'id' => $this->id,
            'company_bank_account_id' => $this->company_bank_account_id,
            'facility_type' => $this->facility_type->value,
            'granted_limit_amount' => (string) $this->granted_limit_amount,
            'utilized_amount' => (string) $this->utilized_amount,
            'available_amount' => (string) $this->available_amount,
            'utilization_percentage' => $percentage,
            'traffic_light' => TrafficLight::forPercentage($percentage)->value,
            'interest_rate_percentage' => (string) $this->interest_rate_percentage,
            'commission_fee_amount' => (string) $this->commission_fee_amount,
            'advance_percentage' => (string) $this->advance_percentage,
            'currency' => $this->currency,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
            'is_active' => $this->is_active,
        ];
    }
}
