<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\ShortReason;

/**
 * A short pick (or its preview, which needs no reason): the quantity found, below the requested one.
 */
final class PickingShortRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'quantity' => ['required', 'numeric', 'min:0', 'max:999999999'],
            'reason' => [$this->routeIs('*.preview') ? 'nullable' : 'required', 'string', Rule::enum(ShortReason::class)],
        ];
    }
}
