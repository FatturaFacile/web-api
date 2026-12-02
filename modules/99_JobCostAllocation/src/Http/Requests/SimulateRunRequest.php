<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Run the monthly allocation as a what-if simulation. */
final class SimulateRunRequest extends FormRequest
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
            'year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'month' => ['required', 'integer', 'min:1', 'max:12'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
