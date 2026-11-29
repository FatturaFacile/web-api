<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to move a load unit to a bin. The optional scanned barcode of the source bin verifies that the unit is where the
 * operator stands.
 */
final class LoadUnitMoveRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'destination_bin_id' => ['required', 'uuid', $this->ownRow('warehouse_bins')],
            'scanned_source_barcode' => ['nullable', 'string', 'max:100'],
        ];
    }
}
