<?php

declare(strict_types=1);

namespace App\Http\Resources;

use App\Models\InvoiceItem;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * @mixin InvoiceItem
 */
class InvoiceItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'product_id' => $this->product_id,
            'description' => $this->description,
            'quantity' => (float) $this->quantity,
            'unit_price' => (float) $this->unit_price,
            'tax_rate' => (float) $this->tax_rate,
            'pa_cig' => $this->pa_cig,
            'pa_cup' => $this->pa_cup,
            'nso_order_line_id' => $this->nso_order_line_id,
            'discount_percentage' => (float) $this->discount_percentage,
            'line_total' => (float) $this->line_total,
            'taric_code' => $this->taric_code,
            'country_of_origin' => $this->country_of_origin,
            'origin_type' => $this->origin_type,
            'made_in_label' => $this->made_in_label,
            'competence_start_date' => $this->competence_start_date?->toDateString(),
            'competence_end_date' => $this->competence_end_date?->toDateString(),
        ];
    }
}
