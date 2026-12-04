<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

/**
 * Query of the data quality screens: the entity, and for the duplicate groups the dedupe key and the page.
 */
final class DataQualityQueryRequest extends FormRequest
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
            'key' => ['sometimes', 'string', 'max:60'],
            'page' => ['sometimes', 'integer', 'min:1'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:100'],
        ];
    }
}
