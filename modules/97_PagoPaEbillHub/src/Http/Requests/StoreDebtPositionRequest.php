<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PagoPaEbillHub\Domain\Enums\SplitKind;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * Open a draft debt position: for an invoice (amount and debtor come from it) or free standing, single payment or installment plan.
 */
final class StoreDebtPositionRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'config_id' => ['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')],
            'invoice_id' => ['nullable', 'uuid', $this->inTenant('invoices')],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'debtor_fiscal_code' => ['nullable', 'string', 'max:16', 'regex:/^[A-Za-z0-9]{11,16}$/'],
            'debtor_full_name' => [Rule::requiredIf(fn (): bool => $this->input('invoice_id') === null && $this->input('customer_id') === null), 'nullable', 'string', 'max:160'],
            'amount_cents' => [Rule::requiredIf(fn (): bool => $this->input('invoice_id') === null), 'nullable', 'integer', 'min:1', 'max:99999999999'],
            'causale' => ['nullable', 'string', 'max:140'],
            'due_date' => [Rule::requiredIf(fn (): bool => $this->input('invoice_id') === null), 'nullable', 'date'],
            'validity_date' => ['nullable', 'date', 'after_or_equal:due_date'],
            'installments' => ['nullable', 'array', 'min:2', 'max:60'],
            'installments.*.amount_cents' => ['required', 'integer', 'min:1'],
            'installments.*.due_date' => ['required', 'date'],
            'splits' => ['nullable', 'array', 'max:4'],
            'splits.*.iban' => ['required', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/'],
            'splits.*.label' => ['nullable', 'string', 'max:80'],
            'splits.*.kind' => ['required', Rule::enum(SplitKind::class)],
            'splits.*.percentage' => ['nullable', 'numeric', 'gt:0', 'lt:100'],
            'splits.*.amount_cents' => ['nullable', 'integer', 'gt:0'],
        ];
    }
}
