<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Queries;

use Modules\IndustrialIot\Application\Services\ComplianceReportService;
use Modules\IndustrialIot\Domain\Enums\DispatchStatus;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Enums\OperatorReasonCode;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Enums\StopCategory;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Modules\Manufacturing\Models\MfgShiftInstance;
use Modules\Manufacturing\Models\MfgWorkCenter;

/**
 * Codes of the module and the reference data the forms need (work centres, open work orders and their phases, shifts).
 */
final class LookupQueries
{
    public function __construct(private readonly ComplianceReportService $compliance) {}

    /**
     * @return array<string, mixed>
     */
    public function dictionary(): array
    {
        $country = $this->compliance->country();

        return [
            'protocol_types' => ProtocolType::values(),
            'machine_statuses' => MachineStatus::values(),
            'display_statuses' => [...MachineStatus::values(), AndonBoardQuery::OFFLINE],
            'stop_categories' => StopCategory::values(),
            'dispatch_statuses' => DispatchStatus::values(),
            'heartbeat_statuses' => HeartbeatStatus::values(),
            'reason_codes' => OperatorReasonCode::values(),
            'node_mapping_keys' => NodeMappingValidator::KEYS,
            'export_formats' => ['json', 'csv', 'pdf'],
            'tenant_country' => $country,
            'compliance_profile' => $this->compliance->strategy($country)->profile(),
        ];
    }

    /**
     * @return array<string, list<array<string, mixed>>>
     */
    public function lookups(): array
    {
        $orders = MfgProductionOrder::query()->whereIn('status', MfgProductionOrder::OpenStatuses)->orderBy('order_number')->limit(200)->get(['id', 'order_number', 'status']);

        return [
            'work_centers' => MfgWorkCenter::query()->orderBy('work_center_code')->limit(500)->get(['id', 'work_center_code', 'name'])
                ->map(static fn (MfgWorkCenter $w): array => ['id' => $w->id, 'code' => $w->work_center_code, 'name' => $w->name])->all(),
            'work_orders' => $orders->map(static fn (MfgProductionOrder $o): array => ['id' => $o->id, 'order_number' => $o->order_number, 'status' => $o->status])->all(),
            'phases' => MfgProductionOrderOperation::query()->whereIn('production_order_id', $orders->pluck('id')->all())->orderBy('sequence')->limit(1000)->get(['id', 'production_order_id', 'sequence', 'name'])
                ->map(static fn (MfgProductionOrderOperation $p): array => ['id' => $p->id, 'production_order_id' => $p->production_order_id, 'sequence' => $p->sequence, 'name' => $p->name])->all(),
            'shifts' => MfgShiftInstance::query()->where('starts_at', '>=', now()->subDays(14))->orderByDesc('starts_at')->limit(100)->get(['id', 'shift_code'])
                ->map(static fn (MfgShiftInstance $s): array => ['id' => $s->id, 'name' => $s->shift_code])->all(),
        ];
    }
}
