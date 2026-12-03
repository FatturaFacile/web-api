<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use App\Models\Contact;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Services\DistributorService;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Models\MspReconciliationFinding;

/**
 * A finding of a reconciliation run.
 *
 * @mixin MspReconciliationFinding
 */
final class FindingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'flag' => $this->flag->value,
            'distributor_line_id' => $this->distributor_line_id,
            'customer_id' => $this->customer_id,
            'customer_name' => $this->customer_id !== null ? ContactName::of(Contact::query()->find($this->customer_id)) : null,
            'cloud_subscription_id' => $this->cloud_subscription_id,
            'sku' => $this->sku,
            'distributor_quantity' => (float) $this->getRawOriginal('distributor_quantity'),
            'billed_quantity' => (float) $this->getRawOriginal('billed_quantity'),
            'unit_cost' => (float) $this->getRawOriginal('unit_cost'),
            'unit_price' => (float) $this->getRawOriginal('unit_price'),
            'cost_total' => (float) $this->getRawOriginal('cost_total'),
            'revenue_total' => (float) $this->getRawOriginal('revenue_total'),
            'margin_percent' => (float) $this->getRawOriginal('margin_percent'),
            'leakage_amount' => (float) $this->getRawOriginal('leakage_amount'),
            'resolution' => $this->resolution,
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'suggested_action' => $this->resolution !== null ? 'none' : app(DistributorService::class)->suggestedAction($this->flag),
        ];
    }
}
