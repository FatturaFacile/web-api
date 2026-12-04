<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * A terminal payment. The raw request and answer stay on the server; the PAN is already masked.
 *
 * @mixin PaymentTerminalTransaction
 */
final class PaymentTerminalTransactionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'pos_order_id' => $this->pos_order_id,
            'fiscal_device_id' => $this->fiscal_device_id,
            'provider' => $this->provider->value,
            'amount' => $this->amount,
            'currency' => $this->currency,
            'status' => $this->status->value,
            'terminal_reference_id' => $this->terminal_reference_id,
            'authorization_code' => $this->authorization_code,
            'masked_pan' => $this->masked_pan,
            'card_brand' => $this->card_brand,
            'qr_payload' => $this->qr_payload,
            'completed_at' => $this->completed_at?->toIso8601String(),
            'is_final' => $this->status->isFinal(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
