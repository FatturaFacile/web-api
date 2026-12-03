<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Freeze a simulated standard cost rollup version into the active standard of its period. The ability is checked by the policy in the controller.
 */
final class FreezeStandardCostRollupVersionRequest extends FormRequest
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
        return [];
    }
}
