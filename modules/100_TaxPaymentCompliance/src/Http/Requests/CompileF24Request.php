<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Application\Services\F24CompilerService;
use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;

/** Compile the periodic F24 from the ERP modules. */
final class CompileF24Request extends FormRequest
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
            'year' => ['required', 'integer', 'between:2000,2100'],
            'period_type' => ['required', Rule::in(['month', 'quarter'])],
            'period' => ['required', 'integer', 'min:1', 'max:'.($this->input('period_type') === 'quarter' ? 4 : 12)],
            'sources' => ['required', 'array', 'min:1'],
            'sources.*' => ['string', Rule::in(F24CompilerService::SOURCES)],
            'apply_credits' => ['sometimes', 'boolean'],
            'payment_due_date' => ['nullable', 'date'],
            'model_type' => ['sometimes', Rule::in(F24ModelType::values())],
            'bank_account_id' => ['nullable', 'uuid'],
        ];
    }
}
