<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;

/**
 * @mixin PagoPaRtReceipt
 */
final class RtReceiptResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'debt_position_id' => $this->debt_position_id,
            'iuv' => $this->iuv,
            'notice_number' => $this->notice_number,
            'ccp' => $this->ccp,
            'psp_id' => $this->psp_id,
            'psp_name' => $this->psp_name,
            'payment_channel' => $this->payment_channel,
            'paid_amount_cents' => $this->paid_amount_cents,
            'fee_cents' => $this->fee_cents,
            'payment_timestamp' => $this->payment_timestamp->toIso8601String(),
            'ledger_entry_id' => $this->ledger_entry_id,
            'reconciliation_status' => $this->reconciliation_status->value,
        ];
    }
}
