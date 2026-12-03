<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GroupConsolidation\Domain\Enums\AccountingStandard;

/**
 * Create or change a consolidation perimeter.
 */
final class SavePerimeterRequest extends FormRequest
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
        $presence = $this->isMethod('PUT') || $this->isMethod('PATCH') ? 'sometimes' : 'required';

        return [
            'code' => [$presence, 'string', 'max:40'],
            'name' => [$presence, 'string', 'max:160'],
            'presentation_currency' => [$presence, Rule::in(['CHF', 'EUR'])],
            'accounting_standard' => [$presence, Rule::in(AccountingStandard::values())],
            'fiscal_year' => [$presence, 'integer', 'min:2000', 'max:2100'],
            'period_start' => [$presence, 'date_format:Y-m-d'],
            'period_end' => [$presence, 'date_format:Y-m-d', 'after_or_equal:period_start'],
            'fx_tolerance' => ['sometimes', 'numeric', 'min:0', 'max:1000000'],
            'in_transit_tolerance' => ['sometimes', 'numeric', 'min:0', 'max:1000000'],
        ];
    }
}
