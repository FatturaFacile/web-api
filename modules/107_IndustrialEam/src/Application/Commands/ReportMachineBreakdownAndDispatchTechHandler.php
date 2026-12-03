<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Commands;

use Illuminate\Support\Facades\Notification;
use Modules\IndustrialEam\Application\Services\AssetService;
use Modules\IndustrialEam\Application\Services\CatalogService;
use Modules\IndustrialEam\Application\Services\LookupService;
use Modules\IndustrialEam\Application\Services\MaintenanceRecipients;
use Modules\IndustrialEam\Application\Services\WorkOrderService;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamWorkOrder;
use Modules\IndustrialEam\Notifications\BreakdownDispatchedNotification;
use Throwable;

/**
 * Handler of the breakdown report: stops the asset, stamps the machine stop, blocks the work center, opens the urgent corrective work order and dispatches
 * the maintenance team (database notification) and the external vendor (mail). A failure to notify never loses the breakdown.
 */
final class ReportMachineBreakdownAndDispatchTechHandler
{
    public function __construct(
        private readonly AssetService $assets,
        private readonly WorkOrderService $workOrders,
        private readonly CatalogService $catalog,
        private readonly MaintenanceRecipients $recipients,
        private readonly LookupService $lookups,
    ) {}

    public function handle(ReportMachineBreakdownAndDispatchTechCommand $command): EamWorkOrder
    {
        if ($command->assetId === null && ($command->assetTag === null || $command->assetTag === '')) {
            throw EamRuleViolation::because('asset_required');
        }

        if ($command->failureCode !== null && $command->failureCode !== '' && ! $this->catalog->failureCodeExists($command->failureCode)) {
            throw EamRuleViolation::because('failure_code_unknown', ['code' => $command->failureCode]);
        }

        $asset = $command->assetId !== null ? $this->assets->find($command->assetId) : $this->assets->findByQr((string) $command->assetTag);

        $workOrder = $this->workOrders->openBreakdown($asset, [
            'failure_description' => $command->failureDescription,
            'failure_code_iso14224' => $command->failureCode,
            'priority' => $command->priority,
            'assigned_technician_id' => $command->technicianId,
            'external_vendor_id' => $command->vendorId,
            'reported_via' => $command->via,
        ], $command->reporterId);

        $this->dispatch($workOrder, $asset);

        return $workOrder;
    }

    private function dispatch(EamWorkOrder $workOrder, EamAsset $asset): void
    {
        try {
            $notification = new BreakdownDispatchedNotification(
                workOrderId: (string) $workOrder->id,
                workOrderNumber: $workOrder->work_order_number,
                assetCode: $asset->asset_code,
                assetName: $asset->name,
                priority: $workOrder->priority->value,
                description: (string) $workOrder->failure_description,
            );

            $team = $this->recipients->resolve([$workOrder->assigned_technician_id, $asset->responsible_user_id]);

            if ($team->isNotEmpty()) {
                Notification::send($team, $notification);
            }

            $email = $this->lookups->supplierEmail($workOrder->external_vendor_id);

            if ($email !== null) {
                Notification::route('mail', $email)->notify($notification);
            }
        } catch (Throwable $exception) {
            report($exception);
        }
    }
}
