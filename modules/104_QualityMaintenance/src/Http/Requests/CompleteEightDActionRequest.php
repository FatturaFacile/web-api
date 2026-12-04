<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Completes an 8D action with its evidence (a document and/or notes; required for the corrective actions to leave D6).
 */
final class CompleteEightDActionRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'evidence_document_id' => ['sometimes', 'nullable', 'uuid'],
            'evidence_notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
        ];
    }
}
