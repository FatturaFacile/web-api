<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Requests;

use App\Http\Requests\Concerns\ValidatesUploadContentLength;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Documents\Http\Requests\Concerns\ValidatesDocumentFields;
use Modules\Documents\Services\DocumentLinkRegistry;

/**
 * Validates a receipt photographed with the mobile app: the image, the preprocessing the app detected and where the receipt belongs (authorization is decided by module.access).
 */
final class CaptureDocumentRequest extends FormRequest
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
            'file' => ['required', 'file', 'max:'.(int) config('dms.capture.max_kilobytes', 20480), 'mimes:jpg,jpeg,png,webp,tif,tiff'],
            'title' => ['nullable', 'string', 'max:255'],
            'document_type' => ['nullable', 'string', 'max:100'],
            'folder_id' => ['nullable', 'uuid', $this->existsInTenant('dms_folders')],
            'is_confidential' => ['sometimes', 'boolean'],
            'tag_ids' => ['nullable', 'array'],
            'tag_ids.*' => ['uuid', $this->existsInTenant('dms_tags')],
            'linkable_type' => ['nullable', 'required_with:linkable_id', 'string', Rule::in(array_keys(app(DocumentLinkRegistry::class)->targets()))],
            'linkable_id' => ['nullable', 'required_with:linkable_type', 'uuid'],
            'allow_duplicate' => ['nullable', 'boolean'],
            'capture' => ['nullable', 'array'],
            'capture.rotation' => ['nullable', 'integer', Rule::in([0, 90, 180, 270])],
            'capture.deskew_angle' => ['nullable', 'numeric', 'between:-45,45'],
            'capture.auto_enhance' => ['nullable', 'boolean'],
            'capture.client_corrected' => ['nullable', 'boolean'],
            'capture.corners' => ['nullable', 'array', 'size:4'],
            'capture.corners.*.x' => ['required_with:capture.corners', 'numeric', 'min:0'],
            'capture.corners.*.y' => ['required_with:capture.corners', 'numeric', 'min:0'],
            'capture.device' => ['nullable', 'string', 'max:120'],
            'capture.app_version' => ['nullable', 'string', 'max:40'],
            'capture.captured_at' => ['nullable', 'date'],
        ];
    }
}
