<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Models\BillDiscountList;
use Modules\BillsPortfolio\Models\BillDiscountListItem;

/**
 * @mixin BillDiscountList
 */
final class DiscountListResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'batch_number' => $this->batch_number,
            'list_number' => $this->list_number,
            'list_type' => $this->list_type->value,
            'status' => $this->status->value,
            'company_bank_account_id' => $this->company_bank_account_id,
            'bank' => $this->whenLoaded('bankAccount', fn (): ?array => $this->bankAccount === null ? null : ['id' => $this->bankAccount->id, 'bank_name' => $this->bankAccount->getAttribute('bank_name'), 'iban' => $this->bankAccount->getAttribute('iban')]),
            'presentation_date' => $this->presentation_date->toDateString(),
            'value_date' => $this->value_date?->toDateString(),
            'currency' => $this->currency,
            'effects_count' => $this->effects_count,
            'total_nominal_amount' => (string) $this->total_nominal_amount,
            'advance_percentage' => (string) $this->advance_percentage,
            'discount_rate_percentage' => (string) $this->discount_rate_percentage,
            'value_days' => $this->value_days,
            'average_bank_days' => (string) $this->average_bank_days,
            'commission_percentage' => (string) $this->commission_percentage,
            'commission_fixed_per_effect' => (string) $this->commission_fixed_per_effect,
            'discount_interest_amount' => (string) $this->discount_interest_amount,
            'collection_commission_amount' => (string) $this->collection_commission_amount,
            'bank_exposure_amount' => (string) $this->bank_exposure_amount,
            'net_proceeds_amount' => (string) $this->net_proceeds_amount,
            'credited_at' => $this->credited_at?->toDateString(),
            'closed_at' => $this->closed_at?->toDateString(),
            'presentation_journal_entry_id' => $this->presentation_journal_entry_id,
            'settlement_journal_entry_id' => $this->settlement_journal_entry_id,
            'notes' => $this->notes,
            'items' => $this->whenLoaded('items', fn (): array => $this->items->map(static fn (BillDiscountListItem $item): array => [
                'id' => $item->id,
                'effect_id' => $item->portfolio_effect_id,
                'protocol_number' => $item->effect?->protocol_number,
                'effect_number' => $item->effect?->effect_number,
                'effect_type' => $item->effect?->effect_type->value,
                'drawee_name' => $item->effect?->drawee_name,
                'due_date' => $item->due_date->toDateString(),
                'nominal_amount' => (string) $item->nominal_amount,
                'exposure_amount' => (string) $item->exposure_amount,
                'bank_days' => $item->bank_days,
                'interest_amount' => (string) $item->interest_amount,
                'commission_amount' => (string) $item->commission_amount,
                'net_amount' => (string) $item->net_amount,
                'status' => $item->status,
            ])->all()),
        ];
    }
}
