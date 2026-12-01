<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlow;

/**
 * @mixin PagoPaFdrFlow
 */
final class FdrFlowResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'flow_id' => $this->flow_id,
            'flow_date' => $this->flow_date->toDateString(),
            'psp_id' => $this->psp_id,
            'psp_name' => $this->psp_name,
            'iur' => $this->iur,
            'regulation_date' => $this->regulation_date?->toDateString(),
            'total_payments_count' => $this->total_payments_count,
            'total_amount_cents' => $this->total_amount_cents,
            'matched_bank_transaction_id' => $this->matched_bank_transaction_id,
            'reconciliation_status' => $this->reconciliation_status->value,
            'discrepancy_cents' => $this->discrepancy_cents,
            'discrepancy_notes' => $this->discrepancy_notes ?? [],
            'items' => $this->whenLoaded('items', fn () => $this->items->map(static fn ($item): array => [
                'id' => $item->id,
                'iuv' => $item->iuv,
                'iur' => $item->iur,
                'paid_amount_cents' => $item->paid_amount_cents,
                'outcome_code' => $item->outcome_code,
                'settlement_date' => $item->settlement_date?->toDateString(),
                'debt_position_id' => $item->debt_position_id,
                'installment_id' => $item->installment_id,
                'match_status' => $item->match_status,
            ])->all()),
        ];
    }
}
