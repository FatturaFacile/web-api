<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Consolidate a simulated run. The run is in the route; the body only confirms the action. */
final class ConsolidateRunRequest extends FormRequest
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
        return ['confirm' => ['sometimes', 'boolean']];
    }
}
