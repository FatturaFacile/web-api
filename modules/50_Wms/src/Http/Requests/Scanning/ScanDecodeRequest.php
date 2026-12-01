<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * A raw scan to decode or to resolve to records.
 */
final class ScanDecodeRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'scan' => ['required', 'string', 'max:1000'],
            'device_uid' => ['nullable', 'string', 'max:80'],
            'warehouse_id' => ['nullable', 'uuid', $this->ownRow('warehouses')],
        ];
    }
}
