<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Requests\PublicApi;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;

/**
 * A draft invoice or proforma created through the public API: nothing is issued, numbered at emission or sent to SDI.
 */
final class PublicInvoiceStoreRequest extends FormRequest
{
    use TenantScopedRules;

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
            'client_id' => ['required', 'uuid', $this->tenantExists('contacts')],
            'invoice_type' => ['nullable', 'string', 'in:standard,proforma'],
            'date' => ['nullable', 'date'],
            'due_date' => $this->filled('date') ? ['nullable', 'date', 'after_or_equal:date'] : ['nullable', 'date'],
            'currency' => ['nullable', 'string', 'size:3'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:1', 'max:100'],
            'lines.*.description' => ['required', 'string', 'max:255'],
            'lines.*.quantity' => ['required', 'numeric', 'min:0.0001'],
            'lines.*.unit_price' => ['required', 'numeric', 'min:0'],
            'lines.*.tax_rate' => ['required', 'numeric', 'min:0', 'max:100'],
            'lines.*.discount_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
