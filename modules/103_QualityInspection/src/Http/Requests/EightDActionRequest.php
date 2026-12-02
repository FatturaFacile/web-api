<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\ActionKind;
use Modules\QualityInspection\Domain\Enums\ActionStatus;

/**
 * Containment (D3), corrective (D5) or preventive (D7) task of an 8D investigation (POST adds, PUT changes).
 */
final class EightDActionRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');

        return [
            'kind' => [$create ? 'required' : 'prohibited', Rule::in(ActionKind::values())],
            'description' => [$create ? 'required' : 'sometimes', 'string', 'max:1000'],
            'assignee_id' => ['nullable', 'uuid', $this->member()],
            'due_date' => ['nullable', 'date'],
            'status' => [$create ? 'prohibited' : 'sometimes', Rule::in(ActionStatus::values())],
        ];
    }
}
