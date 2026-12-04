<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * The credentials are never serialised, only whether they are configured.
 *
 * @mixin IoTGateway
 */
final class GatewayResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $mappings = [];

        foreach (NodeMappingValidator::KEYS as $key) {
            $mappings[$key] = ($this->node_mappings ?? [])[$key] ?? null;
        }

        return [
            'id' => $this->id,
            'work_center_id' => $this->work_center_id,
            'work_center' => $this->workCenter === null ? null : ['id' => $this->workCenter->id, 'code' => $this->workCenter->work_center_code, 'name' => $this->workCenter->name],
            'asset_id' => $this->asset_id,
            'name' => $this->name,
            'code' => $this->code,
            'protocol_type' => $this->protocol_type->value,
            'endpoint_url_or_topic' => $this->endpoint_url_or_topic,
            'node_mappings' => $mappings,
            'has_auth_config' => $this->hasAuthConfig(),
            'micro_stop_threshold_seconds' => $this->micro_stop_threshold_seconds,
            'nominal_cycle_time_seconds' => (string) $this->nominal_cycle_time_seconds,
            'kwh_unit_cost_rate' => (string) $this->kwh_unit_cost_rate,
            'heartbeat_status' => $this->heartbeat_status->value,
            'last_heartbeat_at' => $this->last_heartbeat_at?->toIso8601String(),
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
