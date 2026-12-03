<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\EstvSafeHarbourRate;

/**
 * ESTV safe harbour interest rate.
 *
 * @mixin EstvSafeHarbourRate
 */
final class SafeHarbourRateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'fiscal_year' => $this->fiscal_year,
            'currency' => $this->currency,
            'direction' => $this->direction->value,
            'category' => $this->category->value,
            'min_lending_rate' => $this->min_lending_rate === null ? null : (string) $this->min_lending_rate,
            'max_borrowing_rate' => $this->max_borrowing_rate === null ? null : (string) $this->max_borrowing_rate,
            'circular_reference' => $this->circular_reference,
            'notes' => $this->notes,
            'tenant_id' => $this->tenant_id,
        ];
    }
}
