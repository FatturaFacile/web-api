<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Confirmation of a pick stop; the quantity defaults to the requested one.
 */
final class PickingConfirmRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['quantity' => ['nullable', 'numeric', 'gt:0', 'max:999999999']];
    }
}
