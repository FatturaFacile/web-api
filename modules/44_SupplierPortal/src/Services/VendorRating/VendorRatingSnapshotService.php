<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Event;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Events\VendorRatingTierChanged;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;
use Modules\SupplierPortal\Services\SupplierPortalLedger;
use Modules\SupplierPortal\ValueObjects\RatingResult;

/**
 * Computes the vendor rating of suppliers and persists it as a snapshot for the trend lines.
 *
 * Idempotency: a SCHEDULED snapshot is unique per supplier and period end (a second run the same day updates it), an EVENT
 * snapshot is unique per supplier and day (a burst of receipts rewrites the same row), a MANUAL snapshot is always a new
 * row. Every snapshot carries the score and tier of the snapshot computed before it and their difference. The newest
 * snapshot of a supplier is flagged `is_latest`, the single indexed row the dashboards read.
 */
final readonly class VendorRatingSnapshotService
{
    public function __construct(
        private TenantContext $tenants,
        private VendorRatingEngine $engine,
        private VendorRatingProfileService $profiles,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * Rates one supplier and stores the snapshot. Returns null when the company or supplier does not exist, or when the
     * supplier has nothing to rate yet (no KPI data, no block, no earlier snapshot) and `$keepEmpty` is false.
     */
    public function capture(string $tenantId, string $supplierId, VendorRatingTrigger $trigger, ?CarbonInterface $asOf = null, bool $keepEmpty = false): ?VendorRatingSnapshot
    {
        $tenant = Tenant::query()->find($tenantId);

        if ($tenant === null) {
            return null;
        }

        return $this->tenants->runWithTenant($tenant, function () use ($tenantId, $supplierId, $trigger, $asOf, $keepEmpty): ?VendorRatingSnapshot {
            $supplier = Supplier::query()->where('tenant_id', $tenantId)->find($supplierId);

            if ($supplier === null) {
                return null;
            }

            $asOf ??= now();
            $result = $this->engine->rate($supplier, $this->profiles->forTenant($tenantId), $asOf);

            return $this->persist($tenantId, $supplierId, $trigger, $result, $keepEmpty);
        });
    }

    /**
     * Rates every supplier of the company; returns the number of snapshots written.
     */
    public function captureAll(string $tenantId, VendorRatingTrigger $trigger, ?CarbonInterface $asOf = null): int
    {
        $tenant = Tenant::query()->find($tenantId);

        if ($tenant === null) {
            return 0;
        }

        $written = 0;

        $this->tenants->runWithTenant($tenant, function () use ($tenantId, $trigger, $asOf, &$written): void {
            Supplier::query()->where('tenant_id', $tenantId)->orderBy('id')->select('id')->chunkById(100, function ($suppliers) use ($tenantId, $trigger, $asOf, &$written): void {
                foreach ($suppliers as $supplier) {
                    $written += $this->capture($tenantId, (string) $supplier->id, $trigger, $asOf) !== null ? 1 : 0;
                }
            });
        });

        return $written;
    }

    private function persist(string $tenantId, string $supplierId, VendorRatingTrigger $trigger, RatingResult $result, bool $keepEmpty): ?VendorRatingSnapshot
    {
        $key = match ($trigger) {
            VendorRatingTrigger::Scheduled => 'scheduled:'.$result->periodTo,
            VendorRatingTrigger::Event => 'event:'.$result->periodTo,
            VendorRatingTrigger::Manual => null,
        };

        /** @var array{snapshot: VendorRatingSnapshot, previous_tier: ?string}|null $stored */
        $stored = DB::transaction(function () use ($tenantId, $supplierId, $trigger, $result, $keepEmpty, $key): ?array {
            $existing = $key === null ? null : VendorRatingSnapshot::query()->where('tenant_id', $tenantId)->where('supplier_id', $supplierId)->where('idempotency_key', $key)->first();

            $previous = VendorRatingSnapshot::query()
                ->where('tenant_id', $tenantId)
                ->where('supplier_id', $supplierId)
                ->when($existing !== null, static fn ($query) => $query->where('id', '!=', $existing?->id))
                ->orderByDesc('is_latest')
                ->orderByDesc('computed_at')
                ->orderByDesc('id')
                ->first();

            if ($result->score === null && $result->tier === null && $previous === null && $existing === null && ! $keepEmpty) {
                return null;
            }

            $previousScore = $previous?->total_score;
            $attributes = [
                'tenant_id' => $tenantId,
                'supplier_id' => $supplierId,
                'period_from' => $result->periodFrom,
                'period_to' => $result->periodTo,
                'trigger' => $trigger->value,
                'idempotency_key' => $key,
                'kpis' => $result->kpis,
                'weights' => $result->profile->toArray(),
                'total_score' => $result->score?->value,
                'tier' => $result->tier?->value,
                'previous_score' => $previousScore,
                'previous_tier' => $previous?->tier,
                'score_delta' => $result->score !== null && $previousScore !== null ? Decimal::sub($result->score->value, Decimal::of((string) $previousScore, 2), 2) : null,
                'blocking_reasons' => $result->blockingReasons,
                'is_latest' => true,
                'computed_at' => now(),
            ];

            // A snapshot rewritten under the same idempotency key replaces its own earlier verdict: the tier change is measured against that one.
            $tierBefore = $existing !== null ? $existing->tier : $previous?->tier;
            $snapshot = $existing ?? new VendorRatingSnapshot;
            $snapshot->fill($attributes)->save();

            VendorRatingSnapshot::query()->where('tenant_id', $tenantId)->where('supplier_id', $supplierId)->where('id', '!=', $snapshot->id)->where('is_latest', true)->update(['is_latest' => false]);

            return ['snapshot' => $snapshot, 'previous_tier' => $tierBefore];
        });

        if ($stored === null) {
            return null;
        }

        $snapshot = $stored['snapshot'];

        if ($stored['previous_tier'] !== $snapshot->tier) {
            $this->ledger->record('VENDOR_RATING_TIER_CHANGED', $snapshot, ['supplier_id' => $supplierId, 'from' => $stored['previous_tier'], 'to' => $snapshot->tier, 'score' => $snapshot->total_score]);
            Event::dispatch(new VendorRatingTierChanged($tenantId, $supplierId, $stored['previous_tier'], $snapshot->tier, $snapshot->total_score, (string) $snapshot->id));
        }

        return $snapshot;
    }
}
