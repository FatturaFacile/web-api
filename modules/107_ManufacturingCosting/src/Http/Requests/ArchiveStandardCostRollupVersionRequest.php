<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Archive a frozen standard cost rollup version. The ability is checked by the policy in the controller.
 */
final class ArchiveStandardCostRollupVersionRequest extends FormRequest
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
