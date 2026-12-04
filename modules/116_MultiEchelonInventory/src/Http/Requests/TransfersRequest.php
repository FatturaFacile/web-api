<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Domain\Enums\TransferSuggestionStatus;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\ValidatesOptimizationInput;

/**
 * Filters of the inter-branch transfer suggestions.
 */
final class TransfersRequest extends FormRequest
{
    use ValidatesOptimizationInput;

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
            'warehouse_id' => $this->warehouseRules(),
            'status' => ['sometimes', 'nullable', Rule::in(TransferSuggestionStatus::values())],
        ] + $this->pagingRules();
    }
}
