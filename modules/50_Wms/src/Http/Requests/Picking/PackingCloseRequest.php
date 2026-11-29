<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Closure of a parcel or of an order, with the format of the carrier label to produce.
 */
final class PackingCloseRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['label_format' => ['nullable', 'string', Rule::in(['ZPL', 'PDF', 'zpl', 'pdf'])]];
    }
}
