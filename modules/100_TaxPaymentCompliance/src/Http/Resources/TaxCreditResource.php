<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\TaxCredit;

/**
 * @mixin TaxCredit
 */
final class TaxCreditResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'tax_code' => $this->tax_code,
            'credit_type' => $this->credit_type,
            'credit_year' => $this->credit_year,
            'description' => $this->description,
            'original_amount' => $this->original_amount,
            'used_amount' => $this->used_amount,
            'residual_amount' => $this->residual(),
            'available_from' => $this->available_from?->toDateString(),
            'expires_on' => $this->expires_on?->toDateString(),
            'source' => $this->source,
        ];
    }
}
