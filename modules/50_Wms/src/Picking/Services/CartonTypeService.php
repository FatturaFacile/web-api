<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Modules\Wms\Models\WmsCartonType;
use Modules\Wms\Services\WmsCrudService;

/**
 * Create, update and delete of the carton types of the packing catalogue. Parcels keep the code and the dimensions they were
 * packed with, so a type can be deleted at any time.
 */
final class CartonTypeService extends WmsCrudService
{
    protected function modelClass(): string
    {
        return WmsCartonType::class;
    }
}
