<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\InternationalTaxEngine\Http\Requests\Concerns\DeterminationRules;

/**
 * A posted cross-border document line for the threshold and OSS / IOSS ledger.
 */
final class RecordTransactionRequest extends FormRequest
{
    use DeterminationRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->determinationRules() + [
            'document_number' => ['required', 'string', 'max:60'],
            'document_type' => ['nullable', Rule::in(['invoice', 'credit_note'])],
            'invoice_id' => ['nullable', 'uuid'],
        ];
    }
}
