<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * Photo or document that proves a PhotoEvidence / DocumentUpload parameter.
 */
final class AttachEvidenceRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'parameter_id' => ['required', 'uuid', $this->ownRow('qi_check_parameters')],
            'sample_index' => ['sometimes', 'integer', 'min:1'],
            'file' => ['required', 'file', 'max:10240', 'mimes:jpg,jpeg,png,webp,pdf,doc,docx,xls,xlsx'],
            'note' => ['nullable', 'string', 'max:500'],
        ];
    }
}
