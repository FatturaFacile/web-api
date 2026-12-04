<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\ValidatesOptimizationInput;

/**
 * The what-if of the target service levels per quadrant. Simulating only reads; applying it (the same body) writes the policy and needs the
 * inventory manager.
 */
final class SimulateRequest extends FormRequest
{
    use ValidatesOptimizationInput;

    public function authorize(): bool
    {
        return $this->routeIs('inventory-optimization.simulate.apply') ? Gate::allows('inventory.manage') : true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['warehouse_id' => $this->warehouseRules(), 'service_levels' => ['required', 'array', 'min:1']] + $this->serviceLevelRules();
    }
}
