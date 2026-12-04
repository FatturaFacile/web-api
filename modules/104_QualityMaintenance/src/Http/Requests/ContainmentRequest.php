<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\NcrDetail;

/**
 * Containment of a non-conformity: what is done with the affected goods and the action taken.
 */
final class ContainmentRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'disposition' => ['required', Rule::in(NcrDetail::Dispositions)],
            'action' => ['required', 'string', 'max:10000'],
            'quantity_affected' => ['sometimes', 'numeric', 'min:0'],
            'quantity_defective' => ['sometimes', 'numeric', 'min:0'],
            'estimated_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
        ];
    }
}
