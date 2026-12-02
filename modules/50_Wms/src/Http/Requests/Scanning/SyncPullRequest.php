<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * A terminal asks for the master data and open tasks it needs to work offline; `since` limits it to what changed.
 */
final class SyncPullRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'device_uid' => ['nullable', 'string', 'max:80'],
            'warehouse_id' => ['nullable', 'uuid', $this->ownRow('warehouses')],
            'since' => ['nullable', 'date'],
            'limit' => ['nullable', 'integer', 'min:1', 'max:5000'],
            'offset' => ['nullable', 'integer', 'min:0'],
        ];
    }
}
