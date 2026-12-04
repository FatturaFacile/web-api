<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Domain\Enums\SuggestedAction;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\ValidatesOptimizationInput;

/**
 * Filters of the safety stock / reorder point / EOQ list.
 */
final class ParametersRequest extends FormRequest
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
            'quadrant' => ['sometimes', 'nullable', Rule::in(AbcXyzClassifier::quadrants())],
            'reorder_status' => ['sometimes', 'nullable', Rule::in(['below_rop', 'ok'])],
            'suggested_action' => ['sometimes', 'nullable', Rule::in(SuggestedAction::values())],
        ] + $this->pagingRules();
    }
}
