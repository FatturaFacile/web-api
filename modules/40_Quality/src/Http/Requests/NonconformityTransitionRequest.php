<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Quality\Services\NonconformityService;

/**
 * A manual workflow move of an open non-conformity (containment, root cause analysis, CAPA, verification).
 */
final class NonconformityTransitionRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'to' => ['required', 'string', Rule::in(array_values(array_unique(array_merge(...array_values(NonconformityService::Transitions)))))],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
