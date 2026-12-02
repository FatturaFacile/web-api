<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;

/**
 * @mixin SwissTaxInstallmentSchedule
 */
final class SwissScheduleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $installments = $this->relationLoaded('installments') ? $this->installments : collect();

        return [
            'id' => $this->id,
            'tax_year' => $this->tax_year,
            'canton_code' => $this->canton_code,
            'authority_level' => $this->authority_level->value,
            'vat_method' => $this->vat_method->value,
            'ytd_profit' => $this->ytd_profit,
            'ytd_capital' => $this->ytd_capital,
            'paid_advances_total' => $this->paid_advances_total,
            'estimated_final_tax_liability' => $this->estimated_final_tax_liability,
            'estimated_balance_delta' => $this->estimated_balance_delta,
            'compensatory_interest_rate' => $this->compensatory_interest_rate,
            'default_interest_rate' => $this->default_interest_rate,
            'remunerative_interest' => $this->remunerative_interest,
            'default_interest' => $this->default_interest,
            'calculated_interest_delta' => $this->calculated_interest_delta,
            'synced_on' => $this->synced_on?->toDateString(),
            'pain001_export_id' => $this->last_pain001_export_id,
            'installments' => $installments->map(static fn ($item): array => [
                'id' => $item->id,
                'installment_number' => $item->installment_number,
                'due_date' => $item->due_date?->toDateString(),
                'billed_amount' => $item->billed_amount,
                'paid_amount' => $item->paid_amount,
                'payment_date' => $item->payment_date?->toDateString(),
                'status' => $item->status->value,
                'qr_bill_reference' => $item->qr_bill_reference,
                'has_qr_bill' => $item->qr_bill_payload !== null,
                'qr_bill_creditor' => $item->qr_bill_data['creditor']['name'] ?? null,
                'qr_bill_iban' => $item->qr_bill_data['iban'] ?? null,
            ])->values()->all(),
        ];
    }
}
