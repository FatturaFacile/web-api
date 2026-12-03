<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

final class TimeDailyRecordResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'employee_id' => $this->user_id,
            ...$this->auditValues(),
            'work_location' => $this->resource->work_location?->value,
            'work_location_note' => $this->resource->work_location_note,
            'created_by' => $this->created_by,
        ];
    }
}
