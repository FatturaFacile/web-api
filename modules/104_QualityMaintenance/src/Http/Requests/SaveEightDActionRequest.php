<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\EightDAction;

/**
 * Adds an action to an 8D report (discipline and type are fixed then) or changes an open one.
 */
final class SaveEightDActionRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $creating = $this->route('aid') === null;
        $required = $creating ? 'required' : 'sometimes';

        return [
            'discipline' => $creating ? ['required', 'integer', Rule::in(EightDAction::Disciplines)] : ['prohibited'],
            'type' => $creating ? ['required', Rule::in(EightDAction::Types)] : ['prohibited'],
            'title' => [$required, 'string', 'max:250'],
            'description' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'assignee_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')],
            'target_date' => ['sometimes', 'nullable', 'date'],
            'status' => $creating ? ['prohibited'] : ['sometimes', Rule::in(['in_progress', 'cancelled'])],
            'evidence_document_id' => ['sometimes', 'nullable', 'uuid'],
            'evidence_notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
        ];
    }
}
