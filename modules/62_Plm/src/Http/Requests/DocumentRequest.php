<?php

declare(strict_types=1);

namespace Modules\Plm\Http\Requests;

use Modules\Plm\Models\PlmDocument;

/**
 * Creates a technical document (with its first file) or changes its metadata.
 */
final class DocumentRequest extends PlmFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');

        return [
            'mfg_item_id' => $create ? ['required', 'uuid', $this->ownRow('mfg_items')] : ['prohibited'],
            'revision_id' => $create ? ['nullable', 'uuid', $this->ownRow('plm_item_revisions')] : ['prohibited'],
            'code' => $create ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9._\/-]+$/'] : ['prohibited'],
            'title' => [$create ? 'required' : 'sometimes', 'string', 'max:190'],
            'category' => [$create ? 'required' : 'sometimes', 'string', 'in:'.implode(',', PlmDocument::Categories)],
            'description' => ['nullable', 'string', 'max:5000'],
            'change_note' => ['nullable', 'string', 'max:2000'],
            'file' => $create ? ['required', 'file', 'max:51200'] : ['prohibited'],
        ];
    }
}
