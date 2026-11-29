<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\BillingDocument;

/**
 * @mixin BillingDocument
 */
final class BillingDocumentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'kind' => $this->kind->value,
            'channel' => $this->channel,
            'invoice_id' => $this->invoice_id,
            'currency' => $this->currency,
            'anticipated_total' => $this->anticipated_total,
            'taxable_total' => $this->taxable_total,
            'vat_total' => $this->vat_total,
            'withholding_total' => $this->withholding_total,
            'gross_total' => $this->gross_total,
            'payable_total' => $this->payable_total,
            'lines' => $this->lines ?? [],
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
