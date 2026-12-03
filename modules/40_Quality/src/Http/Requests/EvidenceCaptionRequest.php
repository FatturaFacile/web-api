<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

/**
 * Changing the caption of an evidence file.
 */
final class EvidenceCaptionRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['caption' => ['nullable', 'string', 'max:255']];
    }
}
