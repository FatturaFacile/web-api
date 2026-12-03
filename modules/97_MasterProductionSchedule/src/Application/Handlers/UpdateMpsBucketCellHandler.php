<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Application\Commands\UpdateMpsBucketCellCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsLineWriter;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;
use Modules\MasterProductionSchedule\Domain\Enums\MpsCellField;
use Modules\MasterProductionSchedule\Domain\Enums\MpsScheduleStatus;
use Modules\MasterProductionSchedule\Domain\Events\MpsEvent;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsNotFoundException;
use Modules\MasterProductionSchedule\Domain\Services\TimeFenceGovernance;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsOverrideLog;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * One inline edit of the matrix. The time fences govern it: a frozen (or locked, or released) bucket needs the management
 * override and an audit note, a slushy bucket returns a capacity and material warning, a liquid bucket is free. Every edit is
 * logged, the PAB, ATP and RCCP of the horizon are recalculated, and the line of a bucket already released to MRP follows the
 * new quantity.
 */
final class UpdateMpsBucketCellHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly TimeFenceGovernance $governance,
        private readonly MpsRecalculator $recalculator,
        private readonly MpsLineWriter $lines,
        private readonly EventDispatcher $dispatcher,
    ) {}

    /**
     * @return array{bucket: MpsTimeBucket, warnings: list<string>, summary: array<string, int>}
     */
    public function handle(UpdateMpsBucketCellCommand $command): array
    {
        if ($command->field !== MpsCellField::Lock && $command->value !== null && $command->value < 0) {
            throw new MpsException('A quantity cannot be negative.');
        }

        return DB::transaction(function () use ($command): array {
            $bucket = MpsTimeBucket::query()->where('tenant_id', $command->tenantId)->whereKey($command->bucketId)->lockForUpdate()->first()
                ?? throw new MpsNotFoundException('The time bucket was not found.');
            $schedule = $this->lookup->schedule($command->tenantId, $bucket->mps_item_schedule_id);
            $horizon = $this->lookup->horizon($command->tenantId, $bucket->mps_planning_horizon_id);

            $released = $bucket->released_at !== null;
            $locking = $command->field === MpsCellField::Lock;
            // Locking a bucket is a planner's decision and always allowed; every other edit, and unlocking a released bucket, is governed.
            $warnings = $locking && $command->locked
                ? []
                : $this->governance->assertEditable($bucket->time_fence_zone, $bucket->is_manually_locked && $command->field !== MpsCellField::Lock, $released, $command->managementOverride, $command->note);

            $old = match ($command->field) {
                MpsCellField::ConfirmedMpsReceipt => $bucket->confirmed_mps_receipt_qty,
                MpsCellField::ForecastDemand => $bucket->forecast_demand_qty,
                MpsCellField::Lock => $bucket->is_manually_locked ? '1' : '0',
            };

            match ($command->field) {
                MpsCellField::ConfirmedMpsReceipt => $bucket->forceFill([
                    'confirmed_mps_receipt_qty' => $command->value,
                    'confirmed_is_manual' => $command->value !== null,
                ]),
                MpsCellField::ForecastDemand => $bucket->forceFill([
                    'forecast_demand_qty' => $command->value ?? $bucket->forecast_demand_qty,
                    'forecast_is_manual' => $command->value !== null,
                ]),
                MpsCellField::Lock => $bucket->forceFill(['is_manually_locked' => $command->locked, 'is_frozen' => $command->locked || $released || $bucket->time_fence_zone->value === 'Frozen']),
            };
            if ($command->managementOverride && $command->note !== null) {
                $bucket->override_reason = trim($command->note);
            }
            $bucket->save();

            MpsOverrideLog::query()->create([
                'tenant_id' => $command->tenantId,
                'mps_time_bucket_id' => $bucket->id,
                'mps_item_schedule_id' => $schedule->id,
                'field' => $command->field->value,
                'old_value' => $old,
                'new_value' => $locking ? ($command->locked ? 1 : 0) : $command->value,
                'time_fence_zone' => $bucket->time_fence_zone->value,
                'management_override' => $command->managementOverride,
                'reason' => $command->note,
                'user_id' => $command->userId,
            ]);

            if ($schedule->status === MpsScheduleStatus::Validated) {
                $schedule->forceFill(['status' => MpsScheduleStatus::Draft])->save();
            }

            $summary = $this->recalculator->recalculate($horizon);
            $bucket->refresh();
            if ($released && $command->field === MpsCellField::ConfirmedMpsReceipt) {
                $this->lines->upsert($schedule, $bucket, $command->userId);
            }
            if (in_array(TimeFenceGovernance::WarningManagementOverride, $warnings, true)) {
                $this->dispatcher->publishAndDispatch(new MpsEvent(MpsEvent::FrozenOverride, 'mps_time_bucket', (string) $bucket->id, [
                    'tenant_id' => $command->tenantId, 'schedule_id' => $schedule->id, 'field' => $command->field->value, 'new_value' => $command->value, 'reason' => $command->note,
                ], $command->tenantId));
            }

            return ['bucket' => $bucket, 'warnings' => $warnings, 'summary' => $summary];
        });
    }
}
