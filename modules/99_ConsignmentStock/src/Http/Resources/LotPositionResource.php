<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConsignmentStock\Domain\Services\TrafficLightClassifier;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/**
 * @mixin ConsignmentStockLotPosition
 */
final class LotPositionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $classifier = new TrafficLightClassifier;
        $days = $classifier->daysRemaining(new \DateTimeImmutable('today'), $this->statutory_1year_deadline_date->toDateTimeImmutable());
        $agreement = $this->relationLoaded('agreement') ? $this->agreement : null;
        $partner = $agreement !== null && $agreement->relationLoaded('partner') ? $agreement->partner : null;
        $product = $this->relationLoaded('product') ? $this->product : null;

        return [
            'id' => $this->id,
            'agreement_id' => $this->agreement_id,
            'partner_name' => $partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name.' '.(string) $partner->last_name) : null),
            'direction' => $agreement?->direction->value,
            'source_delivery_note_ddt_id' => $this->source_delivery_note_ddt_id,
            'ddt_number' => $this->source_ddt_number,
            'ddt_date' => $this->source_ddt_date?->toDateString(),
            'delivery_date' => $this->delivery_date->toDateString(),
            'statutory_1year_deadline_date' => $this->statutory_1year_deadline_date->toDateString(),
            'days_remaining' => $days,
            'traffic_light' => $classifier->classify($days)->value,
            'product_id' => $this->product_id,
            'product_name' => $product?->name,
            'sku' => $product?->sku,
            'batch_or_serial_number' => $this->batch_or_serial_number,
            'initial_delivered_qty' => $this->initial_delivered_qty,
            'consumed_invoiced_qty' => $this->consumed_invoiced_qty,
            'returned_to_main_stock_qty' => $this->returned_to_main_stock_qty,
            'remaining_open_qty_at_partner' => $this->remaining_open_qty_at_partner,
            'agreed_unit_price_at_delivery' => $this->agreed_unit_price_at_delivery,
            'currency' => $this->currency,
            'tax_rate' => $this->tax_rate,
            'status' => $this->status->value,
        ];
    }
}
