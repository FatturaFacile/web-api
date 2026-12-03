<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Documents\Services\DocumentLinkRegistry;
use Modules\Documents\Services\DocumentSignatureStatus;

/**
 * Validates the filters of the full-text search (authorization is decided by module.access).
 */
final class SearchDocumentsRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware.
     */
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
            'q' => ['nullable', 'string', 'max:200'],
            'linkable_type' => ['nullable', 'string', Rule::in(array_keys(app(DocumentLinkRegistry::class)->targets()))],
            'linkable_id' => ['nullable', 'uuid'],
            'document_type' => ['nullable', 'string', 'max:100'],
            'folder_id' => ['nullable', 'uuid'],
            'tags' => ['nullable', 'array'],
            'tags.*' => ['string', 'max:100'],
            'date_from' => ['nullable', 'date'],
            'date_to' => ['nullable', 'date', 'after_or_equal:date_from'],
            'signature_status' => ['nullable', Rule::in(DocumentSignatureStatus::States)],
            'source' => ['nullable', Rule::in(['web', 'mobile_camera', 'signature', 'restore', 'api'])],
            'confidential' => ['nullable', 'boolean'],
            'per_page' => ['nullable', 'integer', 'min:5', 'max:100'],
        ];
    }
}
