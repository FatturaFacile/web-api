<?php

declare(strict_types=1);

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Requests\Concerns\ValidatesCustomFields;

/**
 * What can still change on a sales document after its creation: the notes, and the due date of a document not yet
 * issued (a proforma or a draft). The due date of an issued document is part of its ledger entry and payment schedule,
 * so the controller refuses it.
 */
class UpdateInvoiceRequest extends FormRequest
{
    use ValidatesCustomFields;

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
            ...$this->customFieldRules(CustomFieldEntity::Invoice),
            'notes' => ['sometimes', 'nullable', 'string', 'max:2000'],
            // Only a draft can change its print language: an issued invoice answers 422
            'locale' => ['sometimes', 'string', 'in:it-CH,de-CH,fr-CH,it-IT,en'],
            'due_date' => ['sometimes', 'nullable', 'date'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function attributes(): array
    {
        return $this->customFieldAttributes(CustomFieldEntity::Invoice);
    }
}
