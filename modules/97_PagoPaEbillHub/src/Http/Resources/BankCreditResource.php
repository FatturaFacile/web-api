<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use App\Models\BankStatementLine;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The bank credit of a cumulative pagoPA wire, as the reconciliation cockpit shows it.
 *
 * @mixin BankStatementLine
 */
final class BankCreditResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'booking_date' => $this->booking_date?->toDateString(),
            'amount_cents' => (int) round(((float) $this->amount + (float) $this->fee_amount) * 100),
            'description' => $this->description,
            'reference' => $this->reference ?? $this->bank_reference,
            'counterpart_name' => $this->counterpart_name ?? $this->counterparty_name,
            'matched_flow_id' => $this->matched_document_id,
        ];
    }
}
