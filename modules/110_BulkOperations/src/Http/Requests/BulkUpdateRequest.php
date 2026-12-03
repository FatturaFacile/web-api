<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Domain\Enums\BulkUpdateMode;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

/**
 * Selection (ids and/or filters) and changes of a bulk update; shared by the preview and the execution.
 */
final class BulkUpdateRequest extends FormRequest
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
            'entity' => ['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())],
            'ids' => ['sometimes', 'array', 'max:10000'],
            'ids.*' => ['string', 'max:64'],
            'filters' => ['sometimes', 'array'],
            'filters.*' => ['nullable'],
            'search' => ['sometimes', 'nullable', 'string', 'max:200'],
            'changes' => ['required', 'array', 'min:1', 'max:20'],
            'changes.*.field' => ['required', 'string', 'max:100'],
            'changes.*.mode' => ['required', 'string', Rule::enum(BulkUpdateMode::class)],
            'changes.*.value' => ['nullable'],
        ];
    }
}
