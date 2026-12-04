<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\Facades\Gate;
use Modules\GoodsReceiving\Models\GoodsReceipt;

/**
 * @mixin GoodsReceipt
 */
final class GoodsReceiptResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $user = $request->user();
        $can = static fn (string $ability, GoodsReceipt $receipt): bool => $user !== null && Gate::forUser($user)->allows($ability, $receipt);

        return [
            'id' => (string) $this->id,
            'receipt_number' => $this->receipt_number,
            'status' => $this->status->value,
            'purchase_order_id' => (string) $this->purchase_order_id,
            'purchase_order_number' => $this->getAttribute('purchase_order_number'),
            'supplier_id' => (string) $this->supplier_id,
            'supplier_name' => $this->getAttribute('supplier_name'),
            'warehouse_id' => $this->warehouse_id !== null ? (string) $this->warehouse_id : null,
            'warehouse_name' => $this->getAttribute('warehouse_name'),
            'supplier_ddt_number' => $this->supplier_ddt_number,
            'supplier_ddt_date' => $this->supplier_ddt_date?->toDateString(),
            'physical_arrival_date' => $this->physical_arrival_date->toDateString(),
            'carrier_name' => $this->carrier_name,
            'tracking_number' => $this->tracking_number,
            'package_count' => $this->package_count,
            'package_condition' => $this->package_condition->value,
            'package_condition_notes' => $this->package_condition_notes,
            'tolerance_decision' => $this->tolerance_decision,
            'tolerance_approved_by_name' => $this->getAttribute('approver_name'),
            'tolerance_approved_at' => $this->tolerance_approved_at?->toIso8601String(),
            'tolerance_approval_notes' => $this->tolerance_approval_notes,
            'tolerance_rejected_at' => $this->tolerance_rejected_at?->toIso8601String(),
            'tolerance_rejection_notes' => $this->tolerance_rejection_notes,
            'internal_voucher_generated_at' => $this->internal_voucher_generated_at?->toIso8601String(),
            'posted_at' => $this->posted_at?->toIso8601String(),
            'notes' => $this->notes,
            'lines_count' => (int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0)),
            'has_quality_control' => (bool) ($this->getAttribute('has_quality_control') ?? ($this->relationLoaded('lines') && $this->lines->contains(static fn ($line): bool => $line->requires_quality_control))),
            'tolerance_warnings' => $this->tolerance_warnings ?? [],
            'abilities' => [
                'update' => $can('update', $this->resource),
                'delete' => $can('delete', $this->resource),
                'post' => $can('post', $this->resource),
                'approve_tolerance' => $can('approveTolerance', $this->resource),
                'reject_tolerance' => $can('rejectTolerance', $this->resource),
                'resolve_quality' => $can('resolveQuality', $this->resource),
                'raise_ncr' => $can('raiseNcr', $this->resource),
                'cancel' => $can('cancel', $this->resource),
                'download_voucher' => $can('downloadVoucher', $this->resource),
            ],
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
            'lines' => GoodsReceiptLineResource::collection($this->whenLoaded('lines')),
        ];
    }
}
