<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Database\Eloquent\Model;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Services\WmsCrudService;

/**
 * Create, update and delete of packing stations; a station with an open packing session cannot be deleted.
 */
final class PackingStationService extends WmsCrudService
{
    protected function modelClass(): string
    {
        return PackingStation::class;
    }

    protected function assertDeletable(Model $record): void
    {
        if (PackingSession::query()->where('packing_station_id', $record->getKey())->whereIn('status', ['open', 'weighing'])->exists()) {
            throw new BusinessRuleException(__('wms_picking.errors.station_in_use'));
        }
    }
}
