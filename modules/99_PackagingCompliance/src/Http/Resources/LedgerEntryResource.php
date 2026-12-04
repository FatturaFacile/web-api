<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * @mixin ReturnablePackagingLedgerEntry
 */
final class LedgerEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $partner = $this->relationLoaded('partner') ? $this->partner : null;
        $type = $this->relationLoaded('containerTypeModel') ? $this->containerTypeModel : null;
        $company = trim((string) $partner?->company_name);

        return [
            'id' => $this->id,
            'partner_id' => $this->partner_id,
            'partner_name' => $partner === null ? null : ($company !== '' ? $company : trim($partner->first_name.' '.$partner->last_name)),
            'partner_role' => $this->partner_role,
            'document_type' => $this->document_type,
            'document_id' => $this->document_id,
            'document_date' => $this->document_date->toDateString(),
            'due_return_date' => $this->due_return_date?->toDateString(),
            'container_type_id' => $this->container_type_id,
            'container_code' => $type?->code,
            'container_name' => $type?->name,
            'container_type' => $this->container_type,
            'movement_type' => $this->movement_type,
            'delivered_qty' => (float) $this->delivered_qty,
            'returned_qty' => (float) $this->returned_qty,
            'billed_qty' => (float) $this->billed_qty,
            'open_unreturned_qty' => (float) $this->open_unreturned_qty,
            'balance_at_partner' => (float) $this->balance_at_partner,
            'deposit_unit_value' => (float) $this->deposit_unit_value,
            'deposit_total_amount' => (float) $this->deposit_total_amount,
            'currency' => $this->currency,
            'vat_exempt_regime' => $this->vat_exempt_regime,
            'billing_status' => $this->billing_status,
            'is_overdue' => $this->due_return_date !== null && (float) $this->open_unreturned_qty > 0 && $this->due_return_date->toDateString() < CarbonImmutable::now()->toDateString(),
            'billed_invoice_id' => $this->billed_invoice_id,
            'deposit_invoice_id' => $this->deposit_invoice_id,
            'notes' => $this->notes,
        ];
    }
}
