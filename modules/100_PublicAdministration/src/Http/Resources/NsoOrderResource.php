<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PublicAdministration\Models\NsoOrder;

/**
 * @mixin NsoOrder
 */
final class NsoOrderResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contact_id' => $this->contact_id,
            'sales_order_id' => $this->sales_order_id,
            'invoice_id' => $this->invoice_id,
            'related_order_id' => $this->related_order_id,
            'document_kind' => $this->document_kind,
            'cycle' => $this->cycle,
            'status' => $this->status,
            'match_status' => $this->match_status,
            'unmatched_reasons' => $this->unmatched_reasons ?? [],
            'order_id' => $this->order_id,
            'issue_date' => $this->issue_date->toDateString(),
            'buyer_endpoint_id' => $this->buyer_endpoint_id,
            'supplier_endpoint_id' => $this->supplier_endpoint_id,
            'agreement_code' => $this->agreement_code,
            'triplet' => $this->triplet,
            'cig' => $this->cig,
            'cup' => $this->cup,
            'buyer_name' => $this->buyer_name,
            'buyer_vat' => $this->buyer_vat,
            'buyer_fiscal_code' => $this->buyer_fiscal_code,
            'buyer_ipa_code' => $this->buyer_ipa_code,
            'delivery' => [
                'name' => $this->delivery_name,
                'street' => $this->delivery_street,
                'postal_code' => $this->delivery_postal_code,
                'city' => $this->delivery_city,
                'country' => $this->delivery_country,
                'requested_date' => $this->requested_delivery_date?->toDateString(),
            ],
            'currency' => $this->currency,
            'total_net' => (string) $this->total_net,
            'total_gross' => (string) $this->total_gross,
            'note' => $this->note,
            'received_via' => $this->received_via,
            'response_code' => $this->response_code,
            'response_note' => $this->response_note,
            'responded_at' => $this->responded_at?->toIso8601String(),
            'lines_count' => $this->whenCounted('lines'),
            'lines' => NsoOrderLineResource::collection($this->whenLoaded('lines')),
            'events' => NsoOrderEventResource::collection($this->whenLoaded('events')),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
