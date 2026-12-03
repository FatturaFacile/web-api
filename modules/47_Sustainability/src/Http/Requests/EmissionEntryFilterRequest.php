<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Support\ActivityCatalog;

/**
 * Filters of the paginated emission ledger of a reporting period.
 */
final class EmissionEntryFilterRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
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
            'scope' => ['nullable', Rule::in([1, 2, 3])],
            'category' => ['nullable', 'string', 'max:60'],
            'source_document_type' => ['nullable', 'string', 'max:60'],
            'origin' => ['nullable', Rule::in([EsgActivityRecord::OriginManual, EsgActivityRecord::OriginAutomatic, EsgActivityRecord::OriginOcr])],
            'is_verified' => ['nullable', 'boolean'],
            'activity_type' => ['nullable', Rule::in(ActivityCatalog::types())],
            'search' => ['nullable', 'string', 'max:100'],
            'sort' => ['nullable', Rule::in(['activity_date', 'co2e_kg', 'scope', 'category'])],
            'direction' => ['nullable', Rule::in(['asc', 'desc'])],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
