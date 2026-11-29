<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * One scan of the guided pick sequence.
 */
final class PickingScanRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'step' => ['required', 'string', Rule::in(['location', 'item', 'slot'])],
            'barcode' => ['required', 'string', 'max:255'],
        ];
    }
}
