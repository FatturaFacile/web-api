<?php

declare(strict_types=1);

namespace Modules\Procurement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Procurement\Models\GrIrClosingLine;
use Modules\Procurement\Models\GrIrClosingRun;

/**
 * A GR/IR period closing with the accounts used and, when loaded, its lines.
 *
 * @mixin GrIrClosingRun
 */
final class GrIrClosingRunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'period_key' => $this->period_key,
            'period_end' => $this->period_end->toDateString(),
            'status' => $this->status,
            'reversal_status' => $this->reversal_status,
            'reversal_date' => $this->reversal_date->toDateString(),
            'accounting_standard' => $this->accounting_standard,
            'clearing_account_code' => $this->clearing_account_code,
            'accrued_account_code' => $this->accrued_account_code,
            'currency' => $this->currency,
            'total_amount' => (string) $this->total_amount,
            'line_count' => (int) $this->line_count,
            'journal_entry_id' => $this->journal_entry_id,
            'reversal_journal_entry_id' => $this->reversal_journal_entry_id,
            'posted_at' => $this->posted_at?->toIso8601String(),
            'reversed_at' => $this->reversed_at?->toIso8601String(),
            'reversal_reason' => $this->reversal_reason,
            'lines' => $this->whenLoaded('lines', fn () => $this->lines->map(static fn (GrIrClosingLine $line): array => [
                'id' => (string) $line->id,
                'purchase_order_id' => (string) $line->purchase_order_id,
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'supplier_id' => $line->supplier_id,
                'currency' => $line->currency,
                'exchange_rate' => (string) $line->exchange_rate,
                'ordered_quantity' => (string) $line->ordered_quantity,
                'received_quantity' => (string) $line->received_quantity,
                'returned_quantity' => (string) $line->returned_quantity,
                'invoiced_quantity' => (string) $line->invoiced_quantity,
                'open_quantity' => (string) $line->open_quantity,
                'over_invoiced_quantity' => (string) $line->over_invoiced_quantity,
                'unit_price' => (string) $line->unit_price,
                'amount' => (string) $line->amount,
                'amount_base' => (string) $line->amount_base,
            ])->all()),
        ];
    }
}
