<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\Notification;
use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Enums\ShelfLifeTrafficLight;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Notifications\LotExpiryAlertNotification;
use Modules\Inventory\Policies\InventoryManagers;

/**
 * Warns the warehouse managers before lots expire. A lot is announced once for each alert stage it reaches: yellow
 * (30 to 90 days left), its removal alert date (explicit, or expiry minus the item's alert lead days) and red (under 30
 * days). The stage reached is stored on the lot, so running the check again the same day sends nothing.
 */
final class ExpiringLotAlertService
{
    /** Higher is more urgent: a lot never falls back to a stage it already passed. */
    public const array STAGE_RANK = ['yellow' => 1, 'removal' => 2, 'red' => 3];

    public function __construct(
        private readonly ShelfLifeCalculatorService $calculator,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{lots: int, notified_users: int}
     */
    public function run(?string $tenantId = null, ?CarbonImmutable $today = null): array
    {
        $summary = ['lots' => 0, 'notified_users' => 0];

        $tenants = Tenant::query()
            ->when($tenantId !== null, static fn ($query) => $query->whereKey($tenantId))
            ->where('status', 'active')
            ->get();

        foreach ($tenants as $tenant) {
            $result = $this->tenantContext->runWithTenant($tenant, fn (): array => $this->runCurrentTenant($tenant, $today ?? CarbonImmutable::today()));
            $summary['lots'] += $result['lots'];
            $summary['notified_users'] += $result['notified_users'];
        }

        return $summary;
    }

    /**
     * @return array{lots: int, notified_users: int}
     */
    public function runCurrentTenant(Tenant $tenant, CarbonImmutable $today): array
    {
        $entries = [];

        StockLot::query()
            ->where('compliance_status', LotComplianceStatus::Released->value)
            ->where('is_quarantined', false)
            ->whereHas('quants', static fn (Builder $quants) => $quants->where('quantity_on_hand', '>', 0))
            ->where(function ($dates): void {
                $dates->whereNotNull('expiration_date')->orWhereNotNull('best_before_date');
            })
            ->orderBy('id')
            ->chunkById(200, function ($lots) use ($today, &$entries): void {
                foreach ($lots as $lot) {
                    $item = StockItem::query()->find($lot->stock_item_id);
                    $entry = $this->newStage($lot, $item, $today);

                    if ($entry !== null) {
                        $entries[] = $entry;
                    }
                }
            });

        if ($entries === []) {
            return ['lots' => 0, 'notified_users' => 0];
        }

        $recipients = User::query()
            ->whereHas('tenants', static fn (Builder $query) => $query
                ->where('tenants.id', (string) $tenant->id)
                ->whereIn('tenant_user.role', InventoryManagers::ROLES))
            ->get();

        Notification::send($recipients, new LotExpiryAlertNotification($entries));

        return ['lots' => count($entries), 'notified_users' => $recipients->count()];
    }

    /**
     * Stores the stage a lot has reached and returns its notification entry, or null when it is not a new stage.
     *
     * @return array{lot_id: string, lot_number: string, item: string, stage: string, remaining_days: int, governing_date: string}|null
     */
    private function newStage(StockLot $lot, ?StockItem $item, CarbonImmutable $today): ?array
    {
        $assessment = $this->calculator->assessLot($lot, $item, $today);

        if ($assessment->remainingDays === null || $assessment->remainingDays < 0 || $assessment->governingDate === null) {
            return null;
        }

        $stage = $this->stageOf($lot, $item, $assessment->remainingDays, $assessment->trafficLight, $today);

        if ($stage === null) {
            return null;
        }

        $previous = self::STAGE_RANK[(string) $lot->last_alert_stage] ?? 0;

        if (self::STAGE_RANK[$stage] <= $previous) {
            return null;
        }

        $lot->forceFill(['last_alert_stage' => $stage])->save();

        return [
            'lot_id' => (string) $lot->id,
            'lot_number' => (string) $lot->lot_number,
            'item' => $item === null ? '' : (string) $item->name,
            'stage' => $stage,
            'remaining_days' => $assessment->remainingDays,
            'governing_date' => $assessment->governingDate,
        ];
    }

    private function stageOf(StockLot $lot, ?StockItem $item, int $remainingDays, ?ShelfLifeTrafficLight $light, CarbonImmutable $today): ?string
    {
        if ($light === ShelfLifeTrafficLight::Red) {
            return 'red';
        }

        $removal = $lot->removal_alert_date;
        $governing = $this->calculator->governingDate($lot, $item);

        if ($removal === null && $item?->alert_lead_days !== null && $governing !== null) {
            $removal = $governing->subDays((int) $item->alert_lead_days);
        }

        if ($removal !== null && CarbonImmutable::parse($removal->toDateString())->lte($today)) {
            return 'removal';
        }

        return $light === ShelfLifeTrafficLight::Yellow ? 'yellow' : null;
    }
}
