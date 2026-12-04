<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Reconciliation of a pool balance. */
final class AdjustPoolRequest extends FormRequest
{
    use RtiRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->counterpartyRules() + [
            'container_type_id' => $this->typeRule(),
            'delta' => ['required', 'numeric', 'not_in:0', 'between:-1000000,1000000'],
            'waive_demurrage' => ['nullable', 'boolean'],
            'movement_date' => ['nullable', 'date'],
            'linked_document_type' => ['nullable', 'string', 'max:40'],
            'linked_document_id' => ['nullable', 'uuid'],
            'notes' => ['required', 'string', 'max:2000'],
        ];
    }
}
