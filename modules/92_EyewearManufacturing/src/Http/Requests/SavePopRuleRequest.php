<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\PopDisplayType;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Create or change a POP display rule.
 */
final class SavePopRuleRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/'],
            'display_type' => ['required', Rule::in(PopDisplayType::values())],
            'min_quantity' => ['nullable', 'integer', 'min:0', 'max:1000000'],
            'min_amount' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'min_distinct_models' => ['nullable', 'integer', 'min:1', 'max:1000'],
            'free_units' => ['nullable', 'integer', 'min:1', 'max:100'],
            'product_id' => ['nullable', 'uuid', $this->inTenant('products')],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
