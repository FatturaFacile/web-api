<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\OpeningSource;

/**
 * Creates a plan: basics, jurisdiction (detected from the company when omitted), horizon and the opening balances (ledger import or manual).
 */
final class StorePlanRequest extends FormRequest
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
            'name' => ['required', 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'jurisdiction' => ['nullable', Rule::in(Jurisdiction::values())],
            'currency' => ['nullable', Rule::in(['EUR', 'CHF'])],
            'fx_chf_eur' => ['nullable', 'numeric', 'min:0.01', 'max:10'],
            'horizon_months' => ['nullable', 'integer', 'min:12', 'max:60'],
            'start_month' => ['nullable', 'date'],
            'opening_source' => ['required', Rule::in(OpeningSource::values())],
            'opening_as_of' => ['nullable', 'date'],
            'opening' => ['required_if:opening_source,manual', 'array'],
            'opening.*' => ['nullable', 'numeric'],
        ];
    }
}
