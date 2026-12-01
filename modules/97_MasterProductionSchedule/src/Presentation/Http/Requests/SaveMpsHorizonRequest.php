<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;

/**
 * Creates or updates a planning horizon.
 */
final class SaveMpsHorizonRequest extends FormRequest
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
            'code' => ['required', 'string', 'max:48'],
            'name' => ['required', 'string', 'max:160'],
            'is_active' => ['sometimes', 'boolean'],
            'horizon_start' => ['required', 'date'],
            'horizon_end' => ['nullable', 'date', 'after_or_equal:horizon_start'],
            'anchor_date' => ['required', 'date'],
            'bucket_granularity' => ['required', Rule::enum(BucketGranularity::class)],
            'frozen_time_fence_days' => ['required', 'integer', 'min:0', 'max:3650'],
            'slushy_time_fence_days' => ['required', 'integer', 'min:0', 'max:3650'],
            'liquid_time_fence_days' => ['required', 'integer', 'min:0', 'max:3650'],
            'net_demand_consumption_rule' => ['required', Rule::enum(NetDemandConsumptionRule::class)],
            'consumption_backward_buckets' => ['sometimes', 'integer', 'min:0', 'max:12'],
            'consumption_forward_buckets' => ['sometimes', 'integer', 'min:0', 'max:12'],
            'working_calendar_id' => ['nullable', 'uuid'],
        ];
    }
}
