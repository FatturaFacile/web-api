<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierCatalog\Application\Services\MarginRecalculationService;

/**
 * Margin protection: which price changes to recalculate and which margin rule to keep.
 */
final class RecalculateMarginsRequest extends FormRequest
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
            'item_ids' => ['nullable', 'array', 'max:5000'],
            'item_ids.*' => ['uuid'],
            'mode' => ['nullable', Rule::in([MarginRecalculationService::MODE_MARGIN, MarginRecalculationService::MODE_AMOUNT])],
            'update_draft_quotes' => ['nullable', 'boolean'],
        ];
    }
}
