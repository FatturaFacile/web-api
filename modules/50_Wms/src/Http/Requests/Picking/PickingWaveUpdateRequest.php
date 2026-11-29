<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * What can be changed on a wave after it was created: notes, planned start and operator.
 */
final class PickingWaveUpdateRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'planned_start_at' => ['sometimes', 'nullable', 'date'],
            'assigned_user_id' => ['sometimes', 'nullable', 'uuid'],
        ];
    }
}
