<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GoodsReceiving\Enums\QcScope;

/**
 * Create or change the incoming quality-control protocol of an item, an item category or a supplier.
 */
final class SaveQcRuleRequest extends FormRequest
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
            'scope_type' => ['required', Rule::in(QcScope::values())],
            'scope_id' => ['required', 'uuid'],
            'is_required' => ['required', 'boolean'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
