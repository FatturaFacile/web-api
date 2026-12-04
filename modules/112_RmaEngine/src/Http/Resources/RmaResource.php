<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * @mixin RmaAuthorization
 */
final class RmaResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $customer = $this->relationLoaded('customer') ? $this->customer : null;

        return [
            'id' => $this->id,
            'rma_number' => $this->rma_number,
            'legal_entity_id' => $this->legal_entity_id,
            'customer_id' => $this->customer_id,
            'customer_name' => $customer === null ? null : trim((string) ($customer->company_name ?: $customer->first_name.' '.$customer->last_name)),
            'original_sales_order_id' => $this->original_sales_order_id,
            'original_sales_invoice_id' => $this->original_sales_invoice_id,
            'original_pos_order_id' => $this->original_pos_order_id,
            'return_channel' => $this->return_channel->value,
            'status' => $this->status->value,
            'allowed_transitions' => array_map(static fn ($status): string => $status->value, $this->status->allowedTargets()),
            'fiscal_country' => $this->fiscal_country->value,
            'currency' => $this->currency,
            'warehouse_id' => $this->warehouse_id,
            'carrier_code' => $this->carrier_code,
            'tracking_number' => $this->tracking_number,
            'return_label_url' => $this->return_label_url,
            'rma_barcode' => $this->rma_barcode,
            'requested_at' => $this->requested_at?->toIso8601String(),
            'approved_at' => $this->approved_at?->toIso8601String(),
            'in_transit_at' => $this->in_transit_at?->toIso8601String(),
            'received_at' => $this->received_at?->toIso8601String(),
            'inspected_at' => $this->inspected_at?->toIso8601String(),
            'settled_at' => $this->settled_at?->toIso8601String(),
            'rejected_at' => $this->rejected_at?->toIso8601String(),
            'notes' => $this->notes,
            'rejection_reason' => $this->rejection_reason,
            'window_overridden' => $this->window_overridden,
            'total_refund_amount' => $this->total_refund_amount,
            'settlement_summary' => $this->settlement_summary,
            'lines' => RmaLineResource::collection($this->whenLoaded('lines')),
            'history' => $this->whenLoaded('history', fn (): array => $this->history->map(static fn ($entry): array => [
                'id' => $entry->id,
                'from_status' => $entry->from_status,
                'to_status' => $entry->to_status,
                'actor_id' => $entry->actor_id,
                'note' => $entry->note,
                'metadata' => $entry->metadata,
                'created_at' => $entry->created_at?->toIso8601String(),
            ])->all()),
            'inspection_logs' => $this->whenLoaded('inspectionLogs', fn (): array => $this->inspectionLogs->map(static fn ($log): array => [
                'id' => $log->id,
                'rma_line_id' => $log->rma_line_id,
                'action' => $log->action,
                'source' => $log->source,
                'quantity' => $log->quantity,
                'disposition' => $log->disposition,
                'photos' => $log->photos ?? [],
                'notes' => $log->notes,
                'stock_movement_id' => $log->stock_movement_id,
                'supplier_return_id' => $log->supplier_return_id,
                'operator_id' => $log->operator_id,
                'created_at' => $log->created_at?->toIso8601String(),
            ])->all()),
            'documents' => $this->whenLoaded('documents', fn (): array => $this->documents->map(static fn ($document): array => [
                'id' => $document->id,
                'rma_line_id' => $document->rma_line_id,
                'document_type' => $document->document_type->value,
                'document_id' => $document->document_id,
                'reference' => $document->reference,
                'amount' => $document->amount,
                'meta' => $document->meta,
            ])->all()),
        ];
    }
}
