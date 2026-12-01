<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DynamicMultiCurrencyPricing\Application\Services\CurrencyPriceListService;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\ProposalStatus;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;

/**
 * @mixin CurrencyPriceList
 */
final class CurrencyPriceListResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $pending = $this->relationLoaded('proposals')
            ? $this->proposals->first(static fn ($proposal): bool => $proposal->status === ProposalStatus::PENDING)
            : null;

        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'name_key' => $this->name_key,
            'base_price_list_id' => $this->base_price_list_id,
            'base_price_list_name' => $this->whenLoaded('basePriceList', fn () => $this->basePriceList?->name),
            'peg_source_type' => $this->peg_source_type->value,
            'base_currency' => $this->base_currency->value,
            'target_currency' => $this->target_currency->value,
            'pegged_fx_rate' => $this->pegged_fx_rate,
            'fx_source' => $this->fx_source->value,
            'markup_percentage' => $this->markup_percentage,
            'rounding_profile_id' => $this->rounding_profile_id,
            'rounding_profile' => $this->whenLoaded('roundingProfile', fn () => $this->roundingProfile === null ? null : new RoundingProfileResource($this->roundingProfile)),
            'min_margin_percentage' => $this->min_margin_percentage,
            'fx_clause_enabled' => $this->fx_clause_enabled,
            'fx_clause_threshold_pct' => $this->fx_clause_threshold_pct,
            'fx_clause_template_key' => $this->fx_clause_template_key,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
            'is_active' => $this->is_active,
            'last_repriced_at' => $this->last_repriced_at?->toIso8601String(),
            'items_count' => $this->whenCounted('items'),
            'corridor' => $this->whenLoaded('corridorRule', fn () => $this->corridorRule === null ? null : new CorridorRuleResource($this->corridorRule)),
            'corridor_status' => $this->when($this->relationLoaded('corridorRule') && $this->relationLoaded('proposals'), fn () => app(CurrencyPriceListService::class)->corridorStatus($this->resource)?->value),
            'pending_proposal' => $pending === null ? null : new BreachProposalResource($pending),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
