<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

/**
 * Concluding a root cause analysis with the identified root cause.
 */
final class RcaConcludeRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['root_cause' => ['nullable', 'string', 'max:4000']];
    }
}
