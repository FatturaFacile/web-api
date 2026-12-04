<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\NcrDetail;

/**
 * Raises a non-conformity with its quality-maintenance details (POST), or changes the details and the editable fields of an open one (PUT).
 */
final class SaveNcrRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->requiredWhenCreating();

        return [
            'title' => [$required, 'string', 'max:250'],
            'description' => ['sometimes', 'nullable', 'string', 'max:10000'],
            'source' => ['sometimes', Rule::in(QmsNonconformity::Sources)],
            'severity' => ['sometimes', Rule::in(QmsNonconformity::Severities)],
            'detected_at' => ['sometimes', 'date'],
            'owner_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')],
            'root_cause' => ['sometimes', 'nullable', 'string', 'max:10000'],
            'containment_action' => ['sometimes', 'nullable', 'string', 'max:10000'],
            'product_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('products')],
            'lot_number' => ['sometimes', 'nullable', 'string', 'max:80'],
            'quantity_affected' => ['sometimes', 'numeric', 'min:0'],
            'quantity_defective' => ['sometimes', 'numeric', 'min:0'],
            'defect_code' => ['sometimes', 'nullable', 'string', 'max:60'],
            'containment_disposition' => ['sometimes', 'nullable', Rule::in(NcrDetail::Dispositions)],
            'estimated_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'actual_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'due_date' => ['sometimes', 'nullable', 'date'],
            'extended_status' => ['sometimes', Rule::in($this->isCreating() ? ['draft', 'open'] : ['draft', 'open', 'under_investigation', 'containment_applied', 'verification'])],
        ];
    }
}
