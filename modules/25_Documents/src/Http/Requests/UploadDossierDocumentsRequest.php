<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Requests;

use App\Http\Requests\Concerns\ValidatesUploadContentLength;
use Illuminate\Foundation\Http\FormRequest;
use Modules\Documents\Http\Requests\Concerns\ValidatesDocumentFields;

/**
 * Validates the upload of one or more files into the dossier of a business record (authorization is decided by module.access).
 */
final class UploadDossierDocumentsRequest extends FormRequest
{
    use ValidatesDocumentFields, ValidatesUploadContentLength;

    protected function maxContentLengthBytes(): int
    {
        return 60 * 1024 * 1024;
    }

    /**
     * Access is decided by the module.access middleware.
     */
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
            'files' => ['required', 'array', 'min:1', 'max:20'],
            'files.*' => ['file', 'max:25600', 'mimes:pdf,jpg,jpeg,png,gif,webp,tif,tiff,doc,docx,xls,xlsx,csv,txt,xml,zip,eml,msg'],
            'document_type' => ['nullable', 'string', 'max:100'],
            'folder_id' => ['nullable', 'uuid', $this->existsInTenant('dms_folders')],
            'is_confidential' => ['sometimes', 'boolean'],
            'tag_ids' => ['nullable', 'array'],
            'tag_ids.*' => ['uuid', $this->existsInTenant('dms_tags')],
            'comment' => ['nullable', 'string', 'max:500'],
            'allow_duplicate' => ['nullable', 'boolean'],
        ];
    }
}
