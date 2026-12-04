<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Http\Resources\Concerns\ResolvesEntityNames;
use Modules\TransferPricing\Models\RunInvoice;

/**
 * @mixin RunInvoice
 */
final class RunInvoiceResource extends JsonResource
{
    use ResolvesEntityNames;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'run_id' => (string) $this->run_id,
            'agreement_id' => (string) $this->agreement_id,
            'recipient_tenant_id' => (string) $this->recipient_tenant_id,
            'recipient_name' => $this->entityName((string) $this->recipient_tenant_id),
            'active_invoice_id' => $this->active_invoice_id,
            'active_invoice_number' => $this->active_invoice_number,
            'passive_invoice_id' => $this->passive_invoice_id,
            'transaction_link_id' => $this->transaction_link_id,
            'credit_note_id' => $this->credit_note_id,
            'status' => $this->status->value,
            'net_amount' => (string) $this->net_amount,
            'currency' => $this->currency,
            'error_message' => $this->error_message,
        ];
    }
}
