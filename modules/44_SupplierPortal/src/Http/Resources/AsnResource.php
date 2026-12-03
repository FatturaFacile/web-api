<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\AsnLine;
use Modules\SupplierPortal\Models\AsnLogisticUnit;
use Modules\SupplierPortal\Models\AsnLogisticUnitLine;

/**
 * An advance shipping notice with its lines (lot, dates, received quantity) and logistic units (SSCC with the packed lines).
 *
 * @mixin Asn
 */
final class AsnResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'asn_number' => $this->asn_number,
            'status' => $this->status->value,
            'purchase_order_id' => $this->purchase_order_id,
            'purchase_order' => $this->whenLoaded('purchaseOrder', fn (): array => [
                'id' => (string) $this->purchase_order_id,
                'order_number' => (string) $this->purchaseOrder?->order_number,
            ]),
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn () => $this->supplier?->company_name),
            'supplier_ddt_number' => $this->supplier_ddt_number,
            'supplier_ddt_date' => $this->supplier_ddt_date?->toDateString(),
            'ship_date' => $this->ship_date->toDateString(),
            'expected_arrival_date' => $this->expected_arrival_date?->toDateString(),
            'carrier_name' => $this->carrier_name,
            'tracking_number' => $this->tracking_number,
            'packages_count' => $this->packages_count,
            'gross_weight_kg' => $this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null,
            'notes' => $this->notes,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'receiving_started_at' => $this->receiving_started_at?->toIso8601String(),
            'received_at' => $this->received_at?->toIso8601String(),
            'cancelled_at' => $this->cancelled_at?->toIso8601String(),
            'cancel_reason' => $this->cancel_reason,
            'last_purchase_receipt_id' => $this->last_purchase_receipt_id,
            'can_edit' => $this->status->isEditable(),
            'can_submit' => $this->status === AsnStatus::Draft,
            'can_cancel' => in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true),
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (AsnLine $line): array => [
                'id' => (string) $line->id,
                'line_number' => (int) $line->line_number,
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'item_sku' => $line->item_sku,
                'description' => $line->description,
                'uom' => $line->uom,
                'quantity_shipped' => (string) $line->quantity_shipped,
                'quantity_received' => (string) $line->quantity_received,
                'supplier_lot_number' => $line->supplier_lot_number,
                'production_date' => $line->production_date?->toDateString(),
                'lot_expiry_date' => $line->lot_expiry_date?->toDateString(),
                'notes' => $line->notes,
            ])->values()->all()),
            'logistic_units' => $this->whenLoaded('logisticUnits', fn (): array => $this->logisticUnits->map(fn (AsnLogisticUnit $unit): array => [
                'id' => (string) $unit->id,
                'sscc' => (string) $unit->sscc,
                'unit_type' => (string) $unit->unit_type,
                'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null,
                'lines' => $unit->unitLines->map(fn (AsnLogisticUnitLine $link): array => [
                    'asn_line_id' => (string) $link->asn_line_id,
                    'line_number' => $this->lineNumberOf((string) $link->asn_line_id),
                    'quantity' => (string) $link->quantity,
                ])->values()->all(),
            ])->values()->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }

    private function lineNumberOf(string $asnLineId): ?int
    {
        $line = $this->relationLoaded('lines') ? $this->lines->firstWhere('id', $asnLineId) : null;

        return $line !== null ? (int) $line->line_number : null;
    }
}
