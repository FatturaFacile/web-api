<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\EightDReport;

/**
 * Opens an 8D report (from non-conformities or standalone) or changes the header of an active one. Also used to escalate a non-conformity (every field
 * optional then).
 */
final class SaveEightDRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $creatingStandalone = $this->isCreating() && $this->input('origin', 'ncr') !== 'ncr';

        return [
            'title' => [$creatingStandalone ? 'required' : 'sometimes', 'string', 'max:250'],
            'origin' => $this->isCreating() ? ['sometimes', Rule::in(EightDReport::Origins)] : ['prohibited'],
            'kind' => ['sometimes', Rule::in(EightDReport::Kinds)],
            'ncr_ids' => ['sometimes', 'array', 'max:50'],
            'ncr_ids.*' => ['uuid', 'distinct', $this->ownRecord('qms_nonconformities')],
            'leader_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')],
            'target_date' => ['sometimes', 'nullable', 'date'],
        ];
    }
}
