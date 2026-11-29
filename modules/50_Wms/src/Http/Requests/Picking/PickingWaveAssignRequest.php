<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Operator and cart assignment of a wave.
 */
final class PickingWaveAssignRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'user_id' => ['required_without:cart_id', 'nullable', 'uuid'],
            'cart_id' => ['required_without:user_id', 'nullable', 'uuid', $this->ownRow('picking_carts')],
        ];
    }
}
