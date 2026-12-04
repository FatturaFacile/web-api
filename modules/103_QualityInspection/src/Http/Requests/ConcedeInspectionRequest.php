<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * Concession that lets a failed inspection through.
 */
final class ConcedeInspectionRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return ['concession_notes' => ['required', 'string', 'max:2000']];
    }
}
