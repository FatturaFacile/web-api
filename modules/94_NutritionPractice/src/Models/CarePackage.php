<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\ReminderChannel;

/**
 * Treatment pathway: the first visit plus N follow-ups, consumed one per recorded visit.
 *
 * @property string $nutrition_record_id
 * @property string $name
 * @property int $follow_up_visits_included
 * @property int $total_visits_count
 * @property int $used_visits_count
 * @property int $remaining_visits_count
 * @property string $total_price
 * @property string $currency
 * @property CarbonInterface|null $validity_expires_at
 * @property int $follow_up_interval_days
 * @property CarbonInterface|null $next_recommended_visit_date
 * @property ReminderChannel $reminder_channel
 * @property int $reminder_days_before
 * @property CarbonInterface|null $last_reminder_sent_at
 * @property CarbonInterface|null $last_reminder_visit_date
 * @property PackageStatus $status
 */
final class CarePackage extends BaseEnterpriseModel
{
    protected $table = 'nutrition_care_packages';

    protected function casts(): array
    {
        return [
            'reminder_channel' => ReminderChannel::class,
            'status' => PackageStatus::class,
            'validity_expires_at' => 'date',
            'next_recommended_visit_date' => 'date',
            'last_reminder_visit_date' => 'date',
            'last_reminder_sent_at' => 'datetime',
            'total_price' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<NutritionRecord, $this> */
    public function record(): BelongsTo
    {
        return $this->belongsTo(NutritionRecord::class, 'nutrition_record_id');
    }
}
