<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ProjectPortfolio\Models\TaskDependency;

/** @mixin TaskDependency */
final class TaskDependencyResource extends JsonResource
{
    /** @return array<string, mixed> */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'project_id' => $this->project_id,
            'predecessor_node_id' => $this->predecessor_node_id,
            'successor_node_id' => $this->successor_node_id,
            'dependency_type' => $this->dependency_type->value,
            'lag_days' => $this->lag_days,
        ];
    }
}
