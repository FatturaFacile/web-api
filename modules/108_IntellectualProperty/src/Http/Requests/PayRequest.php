<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Record the payment of an annuity / renewal (optionally linked to the expense invoice) or of an inventor award.
 */
final class PayRequest extends FormRequest
{
    use TenantRules;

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
            'paid_date' => ['required', 'date', 'before_or_equal:today'],
            'expense_invoice_id' => ['nullable', 'uuid', $this->existsInTenant('passive_invoices')],
        ];
    }
}
