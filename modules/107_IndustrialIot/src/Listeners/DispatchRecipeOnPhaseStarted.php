<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Listeners;

use Illuminate\Support\Facades\Log;
use Modules\IndustrialIot\Application\Actions\DispatchRecipeAndPartProgramToMachineAction;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\Manufacturing\Events\MesExecutionStartedEvent;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Throwable;

/**
 * Downlink on start: when a shop floor job card (work order phase) is started on a work centre that has an active machine gateway, the part program
 * (the operation code) and the remaining quantity are queued for the machine. A failure never blocks the start of the phase: it is logged.
 */
final class DispatchRecipeOnPhaseStarted
{
    public function __construct(private readonly DispatchRecipeAndPartProgramToMachineAction $action) {}

    public function handle(MesExecutionStartedEvent $event): void
    {
        try {
            $operation = MfgProductionOrderOperation::query()->find($event->entityId);

            if ($operation === null) {
                return;
            }

            $gateway = IoTGateway::query()->where('work_center_id', $operation->work_center_id)->where('is_active', true)->orderBy('code')->first();
            $order = MfgProductionOrder::query()->find($operation->production_order_id);

            if ($gateway === null || $order === null) {
                return;
            }

            $remaining = max(0.0, (float) $order->target_quantity - (float) $order->completed_quantity);
            $program = $operation->operation_code ?? $operation->name ?? $order->order_number;

            $this->action->execute($gateway, $order->id, $operation->id, (string) $program, $remaining > 0 ? $remaining : (float) $order->target_quantity, [], null);
        } catch (Throwable $e) {
            Log::warning('Industrial IoT: automatic recipe dispatch skipped.', ['operation_id' => $event->entityId, 'reason' => $e->getMessage()]);
        }
    }
}
