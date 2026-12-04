<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\FiscalRetail\Services\OfflineSaleSyncService;

/**
 * A batch of sales a till made offline, each identified by the `client_uuid` the till gave it.
 */
final class OfflineSalesRequest extends TicketItemsRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();
        $max = OfflineSaleSyncService::MaxBatch;

        return [
            'pos_terminal_id' => ['nullable', 'uuid', Rule::exists('pos_terminals', 'id')->where(fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))],
            'sales' => ['required', 'array', 'min:1', "max:{$max}"],
            'sales.*.client_uuid' => ['required', 'uuid', 'distinct'],
            'sales.*.pos_session_id' => ['required', 'uuid'],
            'sales.*.offline_receipt_number' => ['nullable', 'string', 'max:50'],
            'sales.*.offline_created_at' => ['nullable', 'date'],
            'sales.*.contact_id' => ['nullable', 'uuid'],
            ...$this->itemRules('sales.*.items'),
            ...$this->paymentRules('sales.*.payments'),
        ];
    }
}
