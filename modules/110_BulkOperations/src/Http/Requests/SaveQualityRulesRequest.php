<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

final class SaveQualityRulesRequest extends FormRequest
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
            'entity_type' => ['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())],
            'rules' => ['required', 'array', 'min:1', 'max:200'],
            'rules.*.rule_type' => ['required', 'string', Rule::in(['normalization', 'integrity', 'deduplication'])],
            'rules.*.rule_code' => ['required', 'string', 'max:60'],
            'rules.*.is_enabled' => ['required', 'boolean'],
            'rules.*.severity' => ['sometimes', 'string', Rule::in(['error', 'warning', 'info'])],
            'rules.*.config' => ['sometimes', 'nullable', 'array'],
        ];
    }
}
