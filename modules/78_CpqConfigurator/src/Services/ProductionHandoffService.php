<?php

declare(strict_types=1);

namespace Modules\CpqConfigurator\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\CpqConfigurator\Models\CpqConfiguredInstance;
use Modules\CpqConfigurator\Models\CpqProductionHandoff;
use Modules\Manufacturing\Contracts\BillOfMaterialsServiceInterface;
use Modules\Manufacturing\Contracts\ProductionPlanningServiceInterface;
use Modules\Manufacturing\DTOs\CreateProductionOrderDTO;
use Modules\Manufacturing\Exceptions\ManufacturingOperationException;
use Modules\Manufacturing\Models\MfgBom;

/**
 * Hand-off of a configured instance to production: the BOM of the instance is released when it is still a draft, the
 * routing is materialised, and a production order is planned with both, so the sales order reaches the scheduler and the
 * MRP without manual re-entry. Every hand-off is recorded against the instance.
 */
final class ProductionHandoffService
{
    public function __construct(
        private readonly BillOfMaterialsServiceInterface $boms,
        private readonly RoutingMaterializer $routings,
        private readonly ProductionPlanningServiceInterface $planning,
    ) {}

    /**
     * @param  array<string, mixed>  $data  quantity, planned_start_date, planned_end_date, sales_order_id, quote_id, warehouse_id, notes
     */
    public function handOff(CpqConfiguredInstance $instance, array $data, ?string $userId): CpqProductionHandoff
    {
        if ($instance->mfg_item_id === null || $instance->mfg_bom_id === null) {
            throw ValidationException::withMessages(['instance' => ['CPQ_CONFIGURATOR.ERR.NOT_MATERIALIZED']]);
        }

        if ($instance->status !== CpqConfiguredInstance::Confirmed) {
            throw ValidationException::withMessages(['instance' => ['CPQ_CONFIGURATOR.ERR.INSTANCE_ARCHIVED']]);
        }

        $start = (string) ($data['planned_start_date'] ?? now()->toDateString());
        $end = (string) ($data['planned_end_date'] ?? Carbon::parse($start)->addDays(max(1, $instance->lead_time_days))->toDateString());

        if ($end < $start) {
            throw ValidationException::withMessages(['planned_end_date' => ['CPQ_CONFIGURATOR.ERR.END_BEFORE_START']]);
        }

        return DB::transaction(function () use ($instance, $data, $userId, $start, $end): CpqProductionHandoff {
            $bom = MfgBom::query()->findOrFail($instance->mfg_bom_id);

            try {
                if ($bom->isDraft()) {
                    $this->boms->activate($bom, $userId);
                }

                $routing = $this->routings->materialize($instance);
                $order = $this->planning->planOrder(new CreateProductionOrderDTO(
                    tenantId: (string) $instance->tenant_id,
                    mfgItemId: (string) $instance->mfg_item_id,
                    targetQuantity: (string) $data['quantity'],
                    plannedStartDate: $start,
                    plannedEndDate: $end,
                    bomId: (string) $instance->mfg_bom_id,
                    routingId: $routing === null ? null : (string) $routing->id,
                    notes: $data['notes'] ?? 'CPQ '.$instance->part_number,
                    salesOrderId: $data['sales_order_id'] ?? null,
                    warehouseId: $data['warehouse_id'] ?? null,
                    createdBy: $userId,
                ));
            } catch (ManufacturingOperationException $exception) {
                throw ValidationException::withMessages(['production' => [$exception->getMessage()]]);
            }

            return CpqProductionHandoff::query()->create([
                'instance_id' => $instance->id,
                'production_order_id' => $order->id,
                'sales_order_id' => $data['sales_order_id'] ?? null,
                'quote_id' => $data['quote_id'] ?? null,
                'quantity' => (string) $data['quantity'],
                'planned_start_date' => $start,
                'planned_end_date' => $end,
                'notes' => $data['notes'] ?? null,
                'created_by' => $userId,
            ]);
        });
    }
}
