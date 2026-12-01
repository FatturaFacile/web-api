<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PackagingCompliance\Models\EnvironmentalDeclaration;
use Modules\PackagingCompliance\Models\EnvironmentalDeclarationLine;

/**
 * @mixin EnvironmentalDeclaration
 */
final class DeclarationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'country_iso' => $this->country_iso,
            'period_type' => $this->period_type,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'consortium_or_form_code' => $this->consortium_or_form_code,
            'total_weight_kg' => (float) $this->total_weight_kg,
            'total_units' => (float) $this->total_units,
            'exempt_amount' => (float) $this->exempt_amount,
            'total_amount' => (float) $this->total_amount,
            'currency' => $this->currency,
            'status' => $this->status,
            'finalized_at' => $this->finalized_at?->toIso8601String(),
            'exported_at' => $this->exported_at?->toIso8601String(),
            'lines' => $this->relationLoaded('lines')
                ? $this->lines->map(static fn (EnvironmentalDeclarationLine $line): array => [
                    'tariff_code' => $line->tariff_code,
                    'material' => $line->material,
                    'total_weight_kg' => (float) $line->total_weight_kg,
                    'total_weight_tons' => (float) $line->total_weight_tons,
                    'total_units' => (float) $line->total_units,
                    'exempt_weight_kg' => (float) $line->exempt_weight_kg,
                    'exempt_amount' => (float) $line->exempt_amount,
                    'net_weight_kg' => (float) $line->net_weight_kg,
                    'net_units' => (float) $line->net_units,
                    'contribution_amount' => (float) $line->contribution_amount,
                ])->values()->all()
                : [],
        ];
    }
}
