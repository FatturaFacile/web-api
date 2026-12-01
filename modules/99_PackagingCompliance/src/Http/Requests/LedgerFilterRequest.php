<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Enums\ContainerKind;
use Modules\PackagingCompliance\Domain\Enums\PartnerRole;

/**
 * Filters of the returnable ledger and of the balances dashboard.
 */
final class LedgerFilterRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'partner_id' => ['nullable', 'uuid'],
            'partner_role' => ['nullable', Rule::enum(PartnerRole::class)],
            'container_type_id' => ['nullable', 'uuid'],
            'container_kind' => ['nullable', Rule::enum(ContainerKind::class)],
            'billing_status' => ['nullable', Rule::enum(BillingStatus::class)],
            'overdue' => ['nullable', 'boolean'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
