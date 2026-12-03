<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use Carbon\CarbonInterface;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Services\StopClassifier;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineStopEvent;

/**
 * State machine of the stops: opens a stop event when the machine leaves production, closes it when production resumes (flagging micro-stops
 * shorter than the gateway threshold) and asks the operator for a reason once an open stop goes past the threshold.
 */
final class StopEventTracker
{
    public function track(IoTGateway $gateway, ?MachineStatus $previous, MachineStatus $next, CarbonInterface $at, ?string $workOrderId, ?string $shiftId): void
    {
        $open = MachineStopEvent::query()->where('gateway_id', $gateway->id)->whereNull('ended_at')->orderByDesc('started_at')->first();
        $threshold = $gateway->micro_stop_threshold_seconds;

        // A stop open in the database wins over the remembered state: the first sample after a restart must not lose it.
        $previousForDecision = $open !== null && $previous === null ? $this->statusOf($open) : $previous;
        $transition = StopClassifier::transition($previousForDecision, $next);

        if ($transition === StopClassifier::CLOSE || $transition === StopClassifier::CLOSE_AND_OPEN) {
            if ($open !== null) {
                $this->close($open, $at, $threshold);
            }
        }

        if ($transition === StopClassifier::OPEN || $transition === StopClassifier::CLOSE_AND_OPEN) {
            $category = $next->stopCategory();

            if ($category !== null) {
                MachineStopEvent::query()->create([
                    'tenant_id' => $gateway->tenant_id,
                    'gateway_id' => $gateway->id,
                    'work_center_id' => $gateway->work_center_id,
                    'work_order_id' => $workOrderId,
                    'shift_id' => $shiftId,
                    'started_at' => $at,
                    'duration_seconds' => 0,
                    'is_micro_stop' => false,
                    'stop_category' => $category->value,
                    'requires_operator_reason' => false,
                ]);
            }

            return;
        }

        if ($transition === StopClassifier::NONE && $open !== null && ! $next->isRunning()) {
            $this->progress($open, $at, $threshold);
        }
    }

    private function close(MachineStopEvent $stop, CarbonInterface $at, int $threshold): void
    {
        $duration = max(0, (int) $stop->started_at->diffInSeconds($at, true));

        $stop->forceFill([
            'ended_at' => $at,
            'duration_seconds' => $duration,
            'is_micro_stop' => StopClassifier::isMicroStop($duration, $threshold),
            'requires_operator_reason' => StopClassifier::requiresReason($stop->stop_category, $duration, $threshold, $stop->operator_reason_code),
        ])->save();
    }

    private function progress(MachineStopEvent $stop, CarbonInterface $at, int $threshold): void
    {
        $duration = max(0, (int) $stop->started_at->diffInSeconds($at, true));

        $stop->forceFill([
            'duration_seconds' => $duration,
            'requires_operator_reason' => StopClassifier::requiresReason($stop->stop_category, $duration, $threshold, $stop->operator_reason_code),
        ])->save();
    }

    private function statusOf(MachineStopEvent $stop): MachineStatus
    {
        return MachineStatus::from($stop->stop_category->value);
    }
}
