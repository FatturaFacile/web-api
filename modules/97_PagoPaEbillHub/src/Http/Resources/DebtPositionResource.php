<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;

/**
 * @mixin PagoPaDebtPosition
 */
final class DebtPositionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'config_id' => $this->config_id,
            'company_id' => $this->company_id,
            'customer_id' => $this->customer_id,
            'invoice_id' => $this->invoice_id,
            'invoice_number' => $this->whenLoaded('invoice', fn () => $this->invoice?->invoice_number),
            'iuv' => $this->iuv,
            'notice_number' => $this->notice_number,
            'cbill_code' => $this->cbill_code,
            'causale' => $this->causale,
            'debtor_fiscal_code' => $this->debtor_fiscal_code,
            'debtor_full_name' => $this->debtor_full_name,
            'amount_cents' => $this->amount_cents,
            'paid_amount_cents' => $this->paid_amount_cents,
            'currency' => $this->currency,
            'due_date' => $this->due_date->toDateString(),
            'validity_date' => $this->validity_date?->toDateString(),
            'is_installment_plan' => $this->is_installment_plan,
            'multi_beneficiary_splits' => $this->multi_beneficiary_splits ?? [],
            'gpd_sync_status' => $this->gpd_sync_status->value,
            'payment_status' => $this->payment_status->value,
            'aca_external_id' => $this->aca_external_id,
            'app_io_message_id' => $this->app_io_message_id,
            'has_notice_pdf' => $this->notice_pdf_path !== null,
            'qr_payload' => $this->whenLoaded('config', fn () => $this->qrPayload()),
            'installments' => $this->whenLoaded('installments', fn () => $this->installments->map(static fn ($installment): array => [
                'id' => $installment->id,
                'installment_number' => $installment->installment_number,
                'iuv' => $installment->iuv,
                'notice_number' => $installment->notice_number,
                'amount_cents' => $installment->amount_cents,
                'due_date' => $installment->due_date->toDateString(),
                'status' => $installment->status->value,
                'transfer_breakdown' => $installment->transfer_breakdown ?? [],
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
