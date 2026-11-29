<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Modules\Wms\Models\PickingWaveRule;
use Modules\Wms\Services\WmsCrudService;

/**
 * Plain create, update and delete of picking wave rules.
 */
final class PickingWaveRuleService extends WmsCrudService
{
    protected function modelClass(): string
    {
        return PickingWaveRule::class;
    }
}
