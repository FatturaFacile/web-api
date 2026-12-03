<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;

/**
 * Keeps the operational status of the plant asset profile coherent with the open work orders and the condition readings of the asset:
 * breakdown while a breakdown work order is open, under maintenance while a work order that stops the asset is in progress, degraded while the latest
 * reading of an active condition rule is a warning or critical, operational otherwise. A decommissioned asset is never changed.
 */
final readonly class PlantStatusService
{
    use ScopedToTenant;

    public function ensureProfile(string $assetId): PlantAssetProfile
    {
        return PlantAssetProfile::query()->where('asset_id', $assetId)->first()
            ?? PlantAssetProfile::create(['tenant_id' => $this->tenantId(), 'asset_id' => $assetId]);
    }

    public function refresh(string $assetId): PlantAssetProfile
    {
        $profile = $this->ensureProfile($assetId);

        if ($profile->operational_status === 'decommissioned') {
            return $profile;
        }

        $status = $this->resolve($assetId);

        if ($status !== $profile->operational_status) {
            $profile->update(['operational_status' => $status]);
        }

        return $profile;
    }

    private function resolve(string $assetId): string
    {
        $open = MaintenanceWorkOrder::query()->where('asset_id', $assetId)->whereIn('status', MaintenanceManagementService::OpenStatuses);
        $details = WorkOrderDetail::query()->whereIn('work_order_id', (clone $open)->select('id'));

        if ((clone $details)->where('kind', 'breakdown')->exists()) {
            return 'breakdown';
        }

        $stopping = (clone $open)->where('status', 'in_progress')->where(static fn ($query) => $query
            ->whereNotNull('downtime_started_at')
            ->orWhereIn('id', WorkOrderDetail::query()->select('work_order_id')->where('stops_asset', true)));

        if ($stopping->exists()) {
            return 'under_maintenance';
        }

        $degraded = ConditionRule::query()->where('asset_id', $assetId)->where('is_active', true)->pluck('id')->contains(static function (string $ruleId): bool {
            $latest = ConditionReading::query()->where('rule_id', $ruleId)->orderByDesc('read_at')->orderByDesc('created_at')->first();

            return $latest !== null && $latest->status !== 'normal';
        });

        return $degraded ? 'degraded' : 'operational';
    }
}
