<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Actions;

use Illuminate\Support\Facades\DB;
use Modules\IndustrialIot\Domain\Enums\DispatchStatus;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Infrastructure\Drivers\ProtocolDriverRegistry;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;

/**
 * Downlink: sends the part program / recipe of a work order phase to the machine. The protocol adapter builds the native command, the command is
 * stored in the outbox (QUEUED) for the edge collector of the plant, which writes it to the controller and acknowledges it. Every dispatch is an
 * audit entry: it is the downlink half of the bidirectional interconnection proof (Industria 4.0 / IEC 62443).
 */
final class DispatchRecipeAndPartProgramToMachineAction
{
    public function __construct(private readonly ProtocolDriverRegistry $drivers) {}

    /**
     * @param  array<string, scalar|null>  $recipeParameters
     */
    public function execute(
        IoTGateway $gateway,
        string $workOrderId,
        ?string $workOrderPhaseId,
        string $partProgramCode,
        float $targetQuantity,
        array $recipeParameters,
        ?string $userId,
    ): MachineDownlinkDispatch {
        if (! $gateway->is_active) {
            throw IndustrialIotException::because('gateway_inactive');
        }

        $order = MfgProductionOrder::query()->find($workOrderId) ?? throw IndustrialIotException::because('work_order_not_found', [], 404);

        if (! in_array($order->status, MfgProductionOrder::OpenStatuses, true)) {
            throw IndustrialIotException::because('work_order_not_open', ['status' => $order->status]);
        }

        if ($workOrderPhaseId !== null) {
            $phase = MfgProductionOrderOperation::query()->find($workOrderPhaseId);

            if ($phase === null || $phase->production_order_id !== $order->id) {
                throw IndustrialIotException::because('work_order_phase_mismatch');
            }
        }

        $payload = $this->drivers->for($gateway->protocol_type)->buildDownlinkPayload($gateway, $partProgramCode, $targetQuantity, $order->order_number, $recipeParameters);

        return DB::transaction(function () use ($gateway, $order, $workOrderPhaseId, $partProgramCode, $targetQuantity, $recipeParameters, $userId, $payload): MachineDownlinkDispatch {
            $dispatch = MachineDownlinkDispatch::query()->create([
                'tenant_id' => $gateway->tenant_id,
                'gateway_id' => $gateway->id,
                'work_order_id' => $order->id,
                'work_order_phase_id' => $workOrderPhaseId,
                'dispatched_by_user_id' => $userId,
                'part_program_code' => $partProgramCode,
                'recipe_parameters' => $recipeParameters,
                'target_quantity' => $targetQuantity,
                'protocol_used' => $gateway->protocol_type->value,
                'command_payload' => $payload,
                'dispatch_status' => DispatchStatus::QUEUED->value,
                'dispatched_at' => now(),
            ]);

            $gateway->forceFill(['current_work_order_id' => $order->id, 'current_part_program_code' => $partProgramCode])->save();

            return $dispatch->refresh();
        });
    }
}
