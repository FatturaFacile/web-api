<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;

/**
 * The link between an ERP record and its event in an external calendar. The hash of the last published content tells the delta sync which
 * changes are echoes of its own writes, so a bidirectional sync never loops.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $binding_id
 * @property ErpEntityType $erp_entity_type
 * @property string $erp_entity_id
 * @property string $external_event_id
 * @property string|null $external_etag
 * @property string $last_synced_hash content hash of the last published version; "dirty" after an edit the ERP overrides, "deleted:" + hash after the user deleted the event
 * @property CarbonInterface|null $event_ends_at end of the published event, to tell a vanished record from one that left the sync window
 */
final class CalendarSyncedEventMapping extends BaseEnterpriseModel
{
    protected $table = 'calendar_synced_event_mappings';

    protected function casts(): array
    {
        return ['erp_entity_type' => ErpEntityType::class, 'event_ends_at' => 'datetime'];
    }

    /** @return BelongsTo<CalendarSyncBinding, $this> */
    public function binding(): BelongsTo
    {
        return $this->belongsTo(CalendarSyncBinding::class, 'binding_id');
    }
}
