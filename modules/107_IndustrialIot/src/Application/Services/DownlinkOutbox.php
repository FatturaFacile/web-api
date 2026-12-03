<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use Illuminate\Support\Collection;
use Modules\IndustrialIot\Domain\Enums\DispatchStatus;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;

/**
 * Outbox of the downlink commands: the edge collector of a plant behind NAT polls the queued commands of its gateways and acknowledges them.
 */
final class DownlinkOutbox
{
    /**
     * @return Collection<int, MachineDownlinkDispatch>
     */
    public function pending(?string $gatewayId, int $limit = 50): Collection
    {
        return MachineDownlinkDispatch::query()
            ->where('dispatch_status', DispatchStatus::QUEUED->value)
            ->whereIn('gateway_id', IoTGateway::query()->where('is_active', true)->when($gatewayId !== null, static fn ($q) => $q->where('id', $gatewayId))->select('id'))
            ->orderBy('dispatched_at')
            ->limit(max(1, min(200, $limit)))
            ->get();
    }

    /**
     * @param  array<string, mixed>|null  $ackPayload
     */
    public function acknowledge(string $dispatchId, bool $success, ?array $ackPayload): MachineDownlinkDispatch
    {
        $dispatch = MachineDownlinkDispatch::query()->find($dispatchId) ?? throw IndustrialIotException::because('dispatch_not_found', [], 404);

        if ($dispatch->dispatch_status !== DispatchStatus::QUEUED) {
            throw IndustrialIotException::because('dispatch_already_closed', ['status' => $dispatch->dispatch_status->value], 409);
        }

        // Only the outcome is recorded: the command itself and the dispatch time stay as they were sent (audit).
        $dispatch->forceFill([
            'dispatch_status' => ($success ? DispatchStatus::ACKNOWLEDGED : DispatchStatus::FAILED)->value,
            'machine_ack_payload' => $ackPayload,
            'acknowledged_at' => now(),
        ])->save();

        return $dispatch->refresh();
    }
}
