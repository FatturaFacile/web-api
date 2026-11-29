<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Enums\VisitType;

/**
 * Scheduled or completed service visit (opening, weekly round, winterizing, shock treatment, extra) with its checklist, photos and consumables.
 *
 * @property string $number
 * @property string $installation_id
 * @property string|null $contract_id
 * @property VisitType $visit_type
 * @property VisitStatus $status
 * @property Carbon $scheduled_date
 * @property Carbon|null $completed_at
 * @property string|null $technician_id
 * @property string|null $crew_label
 * @property list<array{code: string, done: bool, note: string|null}>|null $checklist
 * @property string|null $technician_notes
 * @property bool $backwash_performed
 * @property string|null $water_makeup_m3
 * @property list<array{kind: string, path: string, captured_at: string|null}>|null $photos
 * @property string|null $van_warehouse_id
 */
final class ServiceVisit extends BaseEnterpriseModel
{
    protected $table = 'pool_service_visits';

    protected function casts(): array
    {
        return [
            'visit_type' => VisitType::class,
            'status' => VisitStatus::class,
            'scheduled_date' => 'date:Y-m-d',
            'completed_at' => 'datetime',
            'checklist' => 'array',
            'photos' => 'array',
            'backwash_performed' => 'boolean',
            'water_makeup_m3' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<Installation, $this>
     */
    public function installation(): BelongsTo
    {
        return $this->belongsTo(Installation::class, 'installation_id');
    }

    /**
     * @return BelongsTo<SeasonalContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(SeasonalContract::class, 'contract_id');
    }

    /**
     * @return HasMany<ServiceVisitConsumable, $this>
     */
    public function consumables(): HasMany
    {
        return $this->hasMany(ServiceVisitConsumable::class, 'visit_id');
    }

    /**
     * @return HasOne<WaterChemistryLog, $this>
     */
    public function chemistryLog(): HasOne
    {
        return $this->hasOne(WaterChemistryLog::class, 'visit_id')->latestOfMany('logged_at');
    }
}
