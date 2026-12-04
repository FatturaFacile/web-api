<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * Query filters of the rule list and of the by-date lookups.
 */
final class LookupFiscalRulesRequest extends FormRequest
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
            'country' => ['sometimes', 'string', 'size:2', 'alpha'],
            'rule_type' => ['sometimes', Rule::in(FiscalRule::Types)],
            'code' => ['sometimes', 'string', 'max:60'],
            'on' => ['sometimes', 'date_format:Y-m-d'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:100'],
        ];
    }
}
