<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PickingTask;

/**
 * A pick task of a wave, with its routed lines when they were loaded.
 *
 * @mixin PickingTask
 */
final class PickingTaskResource extends JsonResource
{
    /**
     * @param  array<string, array<string, mixed>>  $locations  floor positions by bin id
     */
    public function __construct(PickingTask $resource, private readonly array $locations = [])
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'picking_wave_id' => $this->picking_wave_id,
            'warehouse_id' => $this->warehouse_id,
            'zone_id' => $this->zone_id,
            'handoff_sequence' => $this->handoff_sequence,
            'assigned_user_id' => $this->assigned_user_id,
            'status' => $this->status,
            'total_lines' => $this->total_lines,
            'estimated_walk_distance_meters' => $this->estimated_walk_distance_meters,
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'wave' => $this->whenLoaded('wave', fn (): ?array => $this->wave !== null ? ['id' => $this->wave->id, 'wave_number' => $this->wave->wave_number, 'strategy' => $this->wave->strategy, 'status' => $this->wave->status] : null),
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(fn ($line): array => (new PickingTaskLineResource($line))->withLocation($this->locations[(string) $line->source_location_id] ?? null)->toArray($request))->all()),
        ];
    }
}
