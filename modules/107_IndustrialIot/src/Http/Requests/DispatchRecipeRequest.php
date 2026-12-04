<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Modules\IndustrialIot\Http\Requests\Concerns\IotRules;

/**
 * Part program / recipe sent to a machine.
 */
final class DispatchRecipeRequest extends FormRequest
{
    use IotRules;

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
            'work_order_id' => ['required', 'uuid', $this->tenantExists('mfg_production_orders')],
            'work_order_phase_id' => ['nullable', 'uuid', $this->tenantExists('mfg_production_order_operations')],
            'part_program_code' => ['required', 'string', 'max:120'],
            'target_quantity' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'recipe_parameters' => ['nullable', 'array', 'max:200'],
        ];
    }

    /**
     * Recipe parameters are name => value pairs; the names may contain dots (OPC-UA node ids), so the values are checked here, not by a wildcard rule.
     *
     * @return list<callable(Validator): void>
     */
    public function after(): array
    {
        return [function (Validator $validator): void {
            $parameters = $this->input('recipe_parameters');

            foreach (is_array($parameters) ? $parameters : [] as $value) {
                if ($value !== null && ! is_scalar($value)) {
                    $validator->errors()->add('recipe_parameters', __('industrial_iot.errors.recipe_parameter_not_scalar'));

                    return;
                }
            }
        }];
    }
}
