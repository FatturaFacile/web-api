<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;

final class OperationListRequest extends FormRequest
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
            'type' => ['sometimes', 'string', Rule::enum(BulkOperationType::class)],
            'status' => ['sometimes', 'string', Rule::enum(BulkOperationStatus::class)],
            'entity_type' => ['sometimes', 'string', 'max:60'],
            'format' => ['sometimes', 'string', Rule::in(['csv', 'xlsx'])],
            'page' => ['sometimes', 'integer', 'min:1'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:100'],
        ];
    }
}
