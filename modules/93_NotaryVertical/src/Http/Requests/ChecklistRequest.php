<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NotaryVertical\Domain\Enums\ChecklistItemType;
use Modules\NotaryVertical\Domain\Enums\ChecklistStatus;

/**
 * Replace the instructional checklist of a dossier (documents and traced payments).
 */
final class ChecklistRequest extends FormRequest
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
            'items' => ['present', 'array', 'max:100'],
            'items.*.item_type' => ['required', Rule::enum(ChecklistItemType::class)],
            'items.*.status' => ['required', Rule::enum(ChecklistStatus::class)],
            'items.*.reference' => ['nullable', 'string', 'max:120'],
            'items.*.document_date' => ['nullable', 'date'],
            'items.*.instrument_kind' => ['nullable', 'string', Rule::in(['assegno_circolare', 'bonifico', 'assegno_bancario', 'contanti'])],
            'items.*.serial_number' => ['nullable', 'string', 'max:60'],
            'items.*.bank_name' => ['nullable', 'string', 'max:120'],
            'items.*.amount' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'items.*.notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
