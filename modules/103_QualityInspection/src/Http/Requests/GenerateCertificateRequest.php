<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Services\CertificateService;

/**
 * EN 10204 certificate of an inspection: type, language and optionally the delivery note it is attached to.
 */
final class GenerateCertificateRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'certificate_type' => ['sometimes', Rule::in(CertificateService::Types)],
            'locale' => ['required', 'string', Rule::in(['it', 'it-IT', 'it-CH', 'de', 'de-CH', 'fr', 'fr-CH', 'en'])],
            'delivery_note_id' => ['nullable', 'uuid', $this->ownRow('delivery_notes')],
        ];
    }
}
