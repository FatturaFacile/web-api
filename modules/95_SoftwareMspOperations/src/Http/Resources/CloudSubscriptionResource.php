<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Services\CloudSubscriptionService;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;

/**
 * A cloud / SaaS subscription of a customer.
 *
 * @mixin MspCloudSubscription
 */
final class CloudSubscriptionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $price = (string) $this->getRawOriginal('unit_price');
        $cost = (string) $this->getRawOriginal('unit_cost');
        $quantity = (string) $this->getRawOriginal('quantity');
        $months = $this->billing_cycle->months();

        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'customer_name' => ContactName::of($this->customer),
            'msp_contract_id' => $this->msp_contract_id,
            'subscription_id' => $this->subscription_id,
            'vendor' => $this->vendor->value,
            'sku' => $this->sku,
            'product_name' => $this->product_name,
            'distributor_ref' => $this->distributor_ref,
            'unit' => $this->unit->value,
            'quantity' => (float) $quantity,
            'unit_price' => (float) $price,
            'unit_cost' => (float) $cost,
            'margin_percent' => Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0,
            'billing_cycle' => $this->billing_cycle->value,
            'billing_anchor' => $this->billing_anchor->toDateString(),
            'status' => $this->status->value,
            'started_on' => $this->started_on->toDateString(),
            'ended_on' => $this->ended_on?->toDateString(),
            'billed_through' => $this->billed_through?->toDateString(),
            'currency' => $this->currency,
            'tax_rate' => (float) $this->getRawOriginal('tax_rate'),
            'current_period' => app(CloudSubscriptionService::class)->currentPeriod($this->resource),
            'monthly_equivalent' => (float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8)),
            'pending_events' => (int) ($this->resource->getAttribute('pending_events') ?? 0),
            'notes' => $this->notes,
        ];
    }
}
