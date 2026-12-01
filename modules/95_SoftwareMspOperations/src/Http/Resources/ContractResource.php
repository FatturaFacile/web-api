<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspContract;

/**
 * A prepaid-hours contract with its balance and rules.
 *
 * @mixin MspContract
 */
final class ContractResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $total = $this->totalHours();
        $balance = $this->balanceHours();
        $threshold = (string) $this->getRawOriginal('min_hours_threshold');

        return [
            'id' => $this->id,
            'contract_number' => $this->contract_number,
            'name' => $this->name,
            'status' => $this->status->value,
            'customer_id' => $this->customer_id,
            'customer_name' => ContactName::of($this->customer),
            'sla_policy_matrix_id' => $this->sla_policy_matrix_id,
            'sla_policy_matrix_name' => $this->slaMatrix?->name,
            'starts_on' => $this->starts_on->toDateString(),
            'ends_on' => $this->ends_on?->toDateString(),
            'purchased_hours' => (float) $this->getRawOriginal('purchased_hours'),
            'rollover_hours' => (float) $this->getRawOriginal('rollover_hours'),
            'consumed_hours' => (float) $this->getRawOriginal('consumed_hours'),
            'balance_hours' => (float) $balance,
            'total_hours' => (float) $total,
            'consumed_percent' => Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0,
            'min_hours_threshold' => (float) $threshold,
            'is_low_balance' => Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0,
            'increment_minutes' => $this->increment_minutes,
            'grace_minutes' => $this->grace_minutes,
            'multiplier_mode' => $this->multiplier_mode->value,
            'band_multipliers' => (object) array_map('floatval', (array) $this->band_multipliers),
            'priority_multipliers' => (object) array_map('floatval', (array) $this->priority_multipliers),
            'business_hours' => $this->business_hours,
            'timezone' => $this->timezone,
            'holiday_country' => $this->holiday_country,
            'holiday_region' => $this->holiday_region,
            'rollover_policy' => $this->rollover_policy->value,
            'rollover_cap_hours' => $this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null,
            'auto_renewal_proposal' => $this->auto_renewal_proposal,
            'renewal_pack_hours' => (float) $this->getRawOriginal('renewal_pack_hours'),
            'renewal_hourly_rate' => (float) $this->getRawOriginal('renewal_hourly_rate'),
            'renewal_tax_rate' => (float) $this->getRawOriginal('renewal_tax_rate'),
            'monthly_fee' => (float) $this->getRawOriginal('monthly_fee'),
            'hourly_rate' => (float) $this->getRawOriginal('hourly_rate'),
            'currency' => $this->currency,
            'service_contract_id' => $this->service_contract_id,
            'financial_links' => (object) ($this->financial_links ?? []),
            'notes' => $this->notes,
            'burn_rate_hours_30d' => $this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null,
            'days_to_depletion' => $this->resource->getAttribute('days_to_depletion'),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
