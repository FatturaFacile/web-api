<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\CashPoolLiquidation;
use Modules\FxHedgingTreasury\Models\CashPoolLiquidationLine;

/**
 * Quarterly liquidation.
 *
 * @mixin CashPoolLiquidation
 */
final class LiquidationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'pool_id' => $this->pool_id,
            'fiscal_year' => $this->fiscal_year,
            'quarter' => $this->quarter,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'status' => $this->status->value,
            'total_credit_interest' => $this->total_credit_interest,
            'total_debit_interest' => $this->total_debit_interest,
            'safe_harbour_breaches' => $this->safe_harbour_breaches,
            'journal_entry_id' => $this->journal_entry_id,
            'posted_at' => $this->posted_at?->toIso8601String(),
            'lines' => $this->relationLoaded('lines') ? $this->lines->map(static fn (CashPoolLiquidationLine $line): array => [
                'id' => (string) $line->getKey(), 'participant_id' => $line->participant_id, 'note_type' => $line->note_type, 'note_number' => $line->note_number,
                'creditor_numbers' => (string) $line->creditor_numbers, 'debtor_numbers' => (string) $line->debtor_numbers, 'credit_rate' => (string) $line->credit_rate, 'debit_rate' => (string) $line->debit_rate,
                'credit_interest' => (string) $line->credit_interest, 'debit_interest' => (string) $line->debit_interest, 'net_interest' => (string) $line->net_interest,
                'withholding_tax_amount' => (string) $line->withholding_tax_amount, 'safe_harbour_status' => $line->safe_harbour_status, 'safe_harbour_detail' => $line->safe_harbour_detail,
            ])->all() : [],
        ];
    }
}
