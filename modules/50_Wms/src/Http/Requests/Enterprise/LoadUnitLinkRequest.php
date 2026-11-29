<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to nest a load unit in another one, or to merge it into another one.
 */
final class LoadUnitLinkRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'target_load_unit_id' => ['required', 'uuid', $this->ownRow('wms_load_units')],
        ];
    }
}
