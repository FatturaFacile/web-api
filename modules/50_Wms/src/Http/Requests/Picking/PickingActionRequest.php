<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * A state change that carries no data (release, re-route, cancel): the request exists so that the verb is authorised in the
 * same place as every other write and so that nothing but the path decides the outcome.
 */
final class PickingActionRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [];
    }
}
