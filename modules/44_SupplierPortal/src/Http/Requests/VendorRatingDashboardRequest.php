<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\VendorRatingTier;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingDashboardService;

/**
 * Filters and sorting of the vendor rating dashboard list.
 */
final class VendorRatingDashboardRequest extends FormRequest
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
            'search' => ['nullable', 'string', 'max:100'],
            'tier' => ['nullable', Rule::in([...VendorRatingTier::values(), VendorRatingDashboardService::Unrated])],
            'min_score' => ['nullable', 'numeric', 'between:0,100'],
            'max_score' => ['nullable', 'numeric', 'between:0,100'],
            'sort' => ['nullable', Rule::in(VendorRatingDashboardService::SortFields)],
            'direction' => ['nullable', Rule::in(['asc', 'desc'])],
            'per_page' => ['nullable', 'integer', 'between:1,100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
