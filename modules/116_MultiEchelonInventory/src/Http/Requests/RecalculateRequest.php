<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\ValidatesOptimizationInput;

/**
 * Runs the optimization now: for the whole company or for one warehouse.
 */
final class RecalculateRequest extends FormRequest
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
        return ['warehouse_id' => $this->warehouseRules()];
    }
}
