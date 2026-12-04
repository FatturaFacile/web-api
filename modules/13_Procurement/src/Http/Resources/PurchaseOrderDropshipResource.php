<?php

declare(strict_types=1);

namespace Modules\Procurement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Procurement\Models\PurchaseOrderDropship;

/**
 * A dropshipment: destination, custom DDT, delivery proof, virtual stock and billing authorisation.
 *
 * @mixin PurchaseOrderDropship
 */
final class PurchaseOrderDropshipResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'purchase_order_id' => $this->purchase_order_id,
            'sales_order_id' => $this->sales_order_id,
            'status' => $this->status,
            'recipient_name' => $this->recipient_name,
            'recipient_street' => $this->recipient_street,
            'recipient_house_number' => $this->recipient_house_number,
            'recipient_postal_code' => $this->recipient_postal_code,
            'recipient_city' => $this->recipient_city,
            'recipient_region' => $this->recipient_region,
            'recipient_country_code' => $this->recipient_country_code,
            'recipient_phone' => $this->recipient_phone,
            'recipient_email' => $this->recipient_email,
            'delivery_notes' => $this->delivery_notes,
            'ddt_number' => $this->ddt_number,
            'ddt_payload' => $this->ddt_payload,
            'supplier_shipment_reference' => $this->supplier_shipment_reference,
            'delivery_proof_reference' => $this->delivery_proof_reference,
            'billing_authorized' => $this->billing_authorized,
            'billing_authorization_reference' => $this->billing_authorization_reference,
            'vat_scheme' => $this->vat_scheme,
            'vat_scheme_source' => $this->vat_scheme_source,
            'vat_buyer_country' => $this->vat_buyer_country,
            'vat_supplier_country' => $this->vat_supplier_country,
            'vat_customer_country' => $this->vat_customer_country,
            'vat_reverse_charge_purchase' => (bool) $this->vat_reverse_charge_purchase,
            'vat_reverse_charge_sale' => (bool) $this->vat_reverse_charge_sale,
            'vat_import' => (bool) $this->vat_import,
            'vat_zero_rated_sale' => (bool) $this->vat_zero_rated_sale,
            'vat_requires_foreign_registration' => (bool) $this->vat_requires_foreign_registration,
            'vat_annotation_keys' => $this->vat_annotation_keys ?? [],
            'vat_legal_reference' => $this->vat_legal_reference,
            'intrastat_required' => (bool) $this->intrastat_required,
            'intrastat_flow' => $this->intrastat_flow,
            'vat_override_reason' => $this->vat_override_reason,
            'vat_overridden_at' => $this->vat_overridden_at?->toIso8601String(),
            'ddt_issued_at' => $this->ddt_issued_at?->toIso8601String(),
            'delivered_at' => $this->delivered_at?->toIso8601String(),
            'billing_authorized_at' => $this->billing_authorized_at?->toIso8601String(),
            'virtual_stock_movements' => $this->whenLoaded('movements', fn () => $this->movements->map(static fn ($movement): array => [
                'purchase_order_line_id' => (string) $movement->purchase_order_line_id,
                'direction' => $movement->direction,
                'quantity_base' => (string) $movement->quantity_base,
                'base_uom' => $movement->base_uom,
                'unit_cost_base' => (string) $movement->unit_cost_base,
                'valued_amount' => (string) $movement->valued_amount,
                'moved_at' => $movement->moved_at->toIso8601String(),
            ])->all()),
        ];
    }
}
