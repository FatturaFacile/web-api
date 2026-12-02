<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * A photo, appraisal, invoice or authority report uploaded to a claim dossier.
 */
final class UploadClaimAttachmentRequest extends FormRequest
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
            'file' => ['required', 'file', 'max:'.(int) config('corporate_insurance.claim_attachment_max_kb'), 'mimes:jpg,jpeg,png,webp,heic,pdf,doc,docx,xls,xlsx,csv,txt'],
            'kind' => ['required', 'string', Rule::in((array) config('corporate_insurance.claim_attachment_kinds'))],
        ];
    }
}
