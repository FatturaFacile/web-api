<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\TaxCode;

/**
 * @mixin TaxCode
 */
final class TaxCodeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'section' => $this->section,
            'tax_group' => $this->tax_group,
            'translation_key' => $this->translation_key,
            'requires_rateazione' => $this->requires_rateazione,
            'requires_mese' => $this->requires_mese,
            'requires_anno' => $this->requires_anno,
            'requires_codice_ente' => $this->requires_codice_ente,
            'requires_matricola' => $this->requires_matricola,
            'allowed_debit' => $this->allowed_debit,
            'allowed_credit' => $this->allowed_credit,
            'penalty_tax_code' => $this->penalty_tax_code,
            'interest_tax_code' => $this->interest_tax_code,
            'is_ravvedimento_code' => $this->is_ravvedimento_code,
        ];
    }
}
