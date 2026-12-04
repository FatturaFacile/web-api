<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Domain\Enums\AbcCriterion;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\ValidatesOptimizationInput;

/**
 * Saves the default optimization policy of the company or, with a warehouse, the policy of that warehouse.
 */
final class UpdatePolicyRequest extends FormRequest
{
    use ValidatesOptimizationInput;

    public function authorize(): bool
    {
        return Gate::allows('inventory.manage');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'warehouse_id' => $this->warehouseRules(),
            'abc_criterion' => ['sometimes', Rule::in(AbcCriterion::values())],
            'abc_a_pct' => ['required_with:abc_b_pct,abc_c_pct', 'numeric', 'min:1', 'max:98'],
            'abc_b_pct' => ['required_with:abc_a_pct,abc_c_pct', 'numeric', 'min:1', 'max:98'],
            'abc_c_pct' => ['required_with:abc_a_pct,abc_b_pct', 'numeric', 'min:0', 'max:98'],
            'lookback_months' => ['sometimes', 'integer', 'min:3', 'max:36'],
            'xyz_x_max_cv' => ['sometimes', 'numeric', 'min:0.01', 'max:10'],
            'xyz_y_max_cv' => ['sometimes', 'numeric', 'gt:xyz_x_max_cv', 'max:20'],
            'intermittent_zero_ratio' => ['sometimes', 'numeric', 'min:0.1', 'max:0.99'],
            'croston_alpha' => ['sometimes', 'numeric', 'min:0.1', 'max:0.3'],
            'excess_stock_days' => ['sometimes', 'integer', 'min:1', 'max:730'],
            'ordering_cost' => ['sometimes', 'numeric', 'min:0', 'max:1000000'],
            'holding_cost_rate_pct' => ['sometimes', 'numeric', 'min:0', 'max:100'],
            'review_period_days' => ['sometimes', 'integer', 'min:1', 'max:365'],
            'default_lead_time_days' => ['sometimes', 'integer', 'min:0', 'max:365'],
            'is_active' => ['sometimes', 'boolean'],
        ] + $this->serviceLevelRules();
    }

    public function after(): array
    {
        return [
            function (Validator $validator): void {
                if ($this->has('abc_a_pct') && $this->has('abc_b_pct') && $this->has('abc_c_pct')
                    && abs((float) $this->input('abc_a_pct') + (float) $this->input('abc_b_pct') + (float) $this->input('abc_c_pct') - 100.0) > 0.01) {
                    $validator->errors()->add('abc_a_pct', __('inventory_optimization.errors.abc_shares_invalid'));
                }
            },
        ];
    }
}
