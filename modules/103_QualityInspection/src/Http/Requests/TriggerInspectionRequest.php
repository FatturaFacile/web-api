<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\TriggerStage;

/**
 * Opens inspections by hand for a product, optionally for one control plan.
 */
final class TriggerInspectionRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'trigger_stage' => ['required', Rule::in(TriggerStage::values())],
            'control_plan_id' => ['nullable', 'uuid', $this->ownRow('qi_control_plans')],
            'product_id' => ['nullable', 'uuid', $this->ownRow('products')],
            'quantity' => ['required', 'numeric', 'gt:0'],
            'source_type' => ['nullable', 'string', 'max:60'],
            'source_id' => ['nullable', 'uuid'],
            'source_reference' => ['nullable', 'string', 'max:120'],
            'lot_id' => ['nullable', 'uuid'],
            'lot_code' => ['nullable', 'string', 'max:80'],
            'serial_number' => ['nullable', 'string', 'max:80'],
            'supplier_id' => ['nullable', 'uuid'],
            'customer_id' => ['nullable', 'uuid'],
            'inspector_id' => ['nullable', 'uuid', $this->member()],
        ];
    }
}
