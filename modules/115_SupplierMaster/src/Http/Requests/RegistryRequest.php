<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Filters, sorting and paging of the supplier registry (also the filters of the export).
 */
final class RegistryRequest extends FormRequest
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
            'country' => ['nullable', Rule::in(['CH', 'IT'])],
            'qualification_status' => ['nullable', Rule::in(['draft', 'pending_review', 'qualified', 'suspended', 'blacklisted'])],
            'rating_tier' => ['nullable', Rule::in(['A', 'B', 'C', 'D'])],
            'certification' => ['nullable', Rule::in(['expiring', 'expired'])],
            'po_blocked' => ['nullable', 'boolean'],
            'search' => ['nullable', 'string', 'max:100'],
            'sort' => ['nullable', Rule::in(['company_name', 'supplier_code', 'rating_score', 'qualification_status', 'created_at'])],
            'direction' => ['nullable', Rule::in(['asc', 'desc'])],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
            'format' => ['sometimes', Rule::in(['csv', 'xlsx', 'pdf'])],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function filters(): array
    {
        return array_filter($this->safe()->only(['country', 'qualification_status', 'rating_tier', 'certification', 'po_blocked', 'search']), static fn (mixed $value): bool => $value !== null && $value !== '');
    }
}
