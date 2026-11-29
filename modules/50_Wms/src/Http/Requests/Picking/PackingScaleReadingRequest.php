<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * A reading pushed by the serial bridge of a workbench.
 */
final class PackingScaleReadingRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['weight_kg' => ['required', 'numeric', 'gt:0', 'max:99999']];
    }
}
