<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\ReferenceInterestRate;

/**
 * @mixin ReferenceInterestRate
 */
final class ReferenceRateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'benchmark' => $this->benchmark->value,
            'category' => $this->category === '' ? null : $this->category,
            'fixing_date' => $this->fixing_date->toDateString(),
            'rate_percent' => (string) $this->rate_percent,
            'source' => $this->source,
        ];
    }
}
