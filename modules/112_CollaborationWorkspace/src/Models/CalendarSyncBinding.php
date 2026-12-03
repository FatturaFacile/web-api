<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Domain\Enums\SyncDirection;

/**
 * The calendar of one user (Outlook 365 or Google Calendar) that receives the ERP events the user picked, and optionally sends back changes.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $user_id
 * @property CalendarProvider $provider
 * @property string $external_calendar_id
 * @property string|null $external_calendar_name
 * @property SyncDirection $sync_direction
 * @property bool $sync_crm_meetings
 * @property bool $sync_field_service_visits
 * @property bool $sync_approved_leaves
 * @property bool $sync_tax_deadlines
 * @property string|null $delta_sync_token
 * @property CarbonInterface|null $last_synced_at
 * @property string|null $last_sync_error
 */
final class CalendarSyncBinding extends BaseEnterpriseModel
{
    protected $table = 'calendar_sync_bindings';

    /** @var list<string> */
    protected $hidden = ['delta_sync_token'];

    /** @var list<string> */
    protected array $auditExclude = ['delta_sync_token'];

    protected function casts(): array
    {
        return [
            'provider' => CalendarProvider::class,
            'sync_direction' => SyncDirection::class,
            'sync_crm_meetings' => 'boolean',
            'sync_field_service_visits' => 'boolean',
            'sync_approved_leaves' => 'boolean',
            'sync_tax_deadlines' => 'boolean',
            'delta_sync_token' => 'encrypted',
            'last_synced_at' => 'datetime',
        ];
    }

    /** @return HasMany<CalendarSyncedEventMapping, $this> */
    public function mappings(): HasMany
    {
        return $this->hasMany(CalendarSyncedEventMapping::class, 'binding_id');
    }

    /**
     * The ERP record types the user switched on.
     *
     * @return list<ErpEntityType>
     */
    public function enabledTypes(): array
    {
        return array_values(array_filter(ErpEntityType::cases(), fn (ErpEntityType $type): bool => (bool) $this->getAttribute($type->bindingFlag())));
    }
}
