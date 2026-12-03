<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Query string filters shared by the list endpoints of the module (each endpoint reads the filters it knows).
 */
final class FilterRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'q' => ['sometimes', 'nullable', 'string', 'max:200'],
            'status' => ['sometimes', 'nullable', 'string', 'max:40'],
            'extended_status' => ['sometimes', 'nullable', 'string', 'max:40'],
            'kind' => ['sometimes', 'nullable', 'string', 'max:40'],
            'type' => ['sometimes', 'nullable', 'string', 'max:40'],
            'scope' => ['sometimes', 'nullable', 'string', 'max:40'],
            'origin' => ['sometimes', 'nullable', 'string', 'max:40'],
            'source' => ['sometimes', 'nullable', 'string', 'max:40'],
            'severity' => ['sometimes', 'nullable', 'string', 'max:40'],
            'priority' => ['sometimes', 'nullable', 'string', 'max:40'],
            'criticality' => ['sometimes', 'nullable', 'string', 'max:40'],
            'node_type' => ['sometimes', 'nullable', 'string', 'max:40'],
            'strategy' => ['sometimes', 'nullable', 'string', 'max:40'],
            'sampling_method' => ['sometimes', 'nullable', 'string', 'max:40'],
            'reference_type' => ['sometimes', 'nullable', 'string', 'max:40'],
            'lot_number' => ['sometimes', 'nullable', 'string', 'max:80'],
            'asset_id' => ['sometimes', 'nullable', 'uuid'],
            'parent_asset_id' => ['sometimes', 'nullable', 'uuid'],
            'plan_id' => ['sometimes', 'nullable', 'uuid'],
            'rule_id' => ['sometimes', 'nullable', 'uuid'],
            'item_id' => ['sometimes', 'nullable', 'uuid'],
            'product_id' => ['sometimes', 'nullable', 'uuid'],
            'ncr_id' => ['sometimes', 'nullable', 'uuid'],
            'owner_id' => ['sometimes', 'nullable', 'uuid'],
            'leader_id' => ['sometimes', 'nullable', 'uuid'],
            'inspector_id' => ['sometimes', 'nullable', 'uuid'],
            'assignee_id' => ['sometimes', 'nullable', 'uuid'],
            'from' => ['sometimes', 'nullable', 'date'],
            'to' => ['sometimes', 'nullable', 'date'],
            'is_active' => ['sometimes', 'nullable', 'boolean'],
            'due' => ['sometimes', 'nullable', 'boolean'],
            'overdue' => ['sometimes', 'nullable', 'boolean'],
            'tree' => ['sometimes', 'nullable', 'boolean'],
            'include_closed' => ['sometimes', 'nullable', 'boolean'],
            'group_by' => ['sometimes', 'nullable', 'in:status'],
            'per_page' => ['sometimes', 'nullable', 'integer', 'min:1', 'max:100'],
            'page' => ['sometimes', 'nullable', 'integer', 'min:1'],
        ];
    }
}
