<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\ChemicalCode;
use Modules\PoolWellness\Domain\Enums\DosingTarget;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Create or replace a company dosing rule (the global reference rules cannot be changed).
 */
final class SaveDosingRuleRequest extends FormRequest
{
    use PoolRules;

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
            'code' => ['required', 'string', 'max:60', 'regex:/^[A-Z0-9_]+$/', Rule::unique('pool_chemical_dosing_rules', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'chemical_code' => ['required', Rule::enum(ChemicalCode::class)],
            'product_id' => ['nullable', 'uuid', $this->inTenant('products')],
            'product_name' => ['nullable', 'string', 'max:160'],
            'concentration_percent' => ['required', 'numeric', 'gt:0', 'max:100'],
            'target' => ['required', Rule::enum(DosingTarget::class)],
            'calculation_mode' => ['required', Rule::enum(CalculationMode::class)],
            'amount_per_m3' => ['required', 'numeric', 'min:0', 'max:100000'],
            'per_delta' => ['required', 'numeric', 'gt:0', 'max:1000'],
            'unit' => ['required', Rule::in(['G', 'ML'])],
            'priority' => ['nullable', 'integer', 'between:1,9999'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
