<?php

declare(strict_types=1);

namespace Modules\Plm\Http\Requests;

/**
 * A new file of an existing technical document.
 */
final class DocumentVersionRequest extends PlmFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:51200'],
            'change_note' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
