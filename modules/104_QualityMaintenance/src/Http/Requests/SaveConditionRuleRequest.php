<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\ConditionRule;

/**
 * Creates or changes a condition monitoring rule (the asset cannot change).
 */
final class SaveConditionRuleRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->requiredWhenCreating();

        return [
            'asset_id' => $this->isCreating() ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['prohibited'],
            'name' => [$required, 'string', 'max:200'],
            'parameter_code' => [$required, 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/'],
            'unit' => ['sometimes', 'nullable', 'string', 'max:20'],
            'direction' => [$required, Rule::in(ConditionRule::Directions)],
            'warning_threshold' => [$required, 'numeric'],
            'critical_threshold' => [$required, 'numeric'],
            'plan_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('eam_maintenance_plans')],
            'auto_work_order' => ['sometimes', 'boolean'],
            'cooldown_hours' => ['sometimes', 'integer', 'min:0', 'max:8760'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
