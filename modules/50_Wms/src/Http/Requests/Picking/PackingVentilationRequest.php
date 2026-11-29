<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Which order of a wave a scanned product goes into.
 */
final class PackingVentilationRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'wave_id' => ['required', 'uuid', $this->ownRow('picking_waves')],
            'barcode' => ['required', 'string', 'max:255'],
        ];
    }
}
