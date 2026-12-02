<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Filters of the MPS matrix.
 */
final class MpsMatrixRequest extends FormRequest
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
            'warehouse_id' => ['nullable', 'uuid'],
            'search' => ['nullable', 'string', 'max:100'],
        ];
    }
}
