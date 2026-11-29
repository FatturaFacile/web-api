<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Several pick stops of a task confirmed at once.
 */
final class PickingConfirmBatchRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'line_ids' => ['required', 'array', 'min:1', 'max:500'],
            'line_ids.*' => ['uuid', $this->ownRow('picking_task_lines')],
        ];
    }
}
