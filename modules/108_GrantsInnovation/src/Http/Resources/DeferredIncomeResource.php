<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;

/**
 * @mixin DeferredIncomeSchedule
 */
final class DeferredIncomeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'dossier_id' => filled($this->dossier_id) ? (string) $this->dossier_id : null,
            'fixed_asset_id' => filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null,
            'fiscal_year' => $this->fiscal_year,
            'asset_depreciation_rate_pct' => is_numeric($this->asset_depreciation_rate_pct) ? (float) $this->asset_depreciation_rate_pct : null,
            'asset_depreciation_amount' => is_numeric($this->asset_depreciation_amount) ? (float) $this->asset_depreciation_amount : null,
            'grant_revenue_recognized_amount' => is_numeric($this->grant_revenue_recognized_amount) ? (float) $this->grant_revenue_recognized_amount : null,
            'remaining_deferred_income_balance' => is_numeric($this->remaining_deferred_income_balance) ? (float) $this->remaining_deferred_income_balance : null,
            'journal_entry_id' => filled($this->journal_entry_id) ? (string) $this->journal_entry_id : null,
            'is_posted' => $this->is_posted,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
