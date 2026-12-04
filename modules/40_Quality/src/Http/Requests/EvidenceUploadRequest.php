<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

use Modules\Quality\Models\QmsEvidence;

/**
 * Upload of a photo or document (up to 10 MB) with an optional caption.
 */
final class EvidenceUploadRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:10240', 'mimes:'.implode(',', QmsEvidence::Extensions)],
            'caption' => ['nullable', 'string', 'max:255'],
        ];
    }
}
