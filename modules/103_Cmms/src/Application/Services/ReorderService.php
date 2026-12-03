<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Notification;
use Modules\Cmms\Application\Contracts\RequisitionGateway;
use Modules\Cmms\Application\Contracts\StockGateway;
use Modules\Cmms\Domain\Enums\ReorderStatus;
use Modules\Cmms\Domain\Enums\ReorderTrigger;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Domain\Services\StockHealthClassifier;
use Modules\Cmms\Models\CmmsReorderRequest;
use Modules\Cmms\Models\CmmsSparePart;
use Modules\Cmms\Notifications\SparePartReorderNotification;
use Throwable;

/**
 * Automated reordering of the critical spare parts. When the stock of a part falls to its reorder point (after a work order consumed it, a movement of the
 * inventory or the scheduled check) one pending request is raised for the product and the managers are notified; approving it creates a draft purchase
 * requisition in the procurement module.
 */
final class ReorderService
{
    private const array MANAGER_ROLES = ['owner', 'admin', 'operations_manager', 'service_manager', 'procurement_manager'];

    public function __construct(
        private readonly StockGateway $stock,
        private readonly RequisitionGateway $requisitions,
        private readonly StockHealthClassifier $classifier,
        private readonly NumberGenerator $numbers,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CmmsReorderRequest>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return CmmsReorderRequest::query()
            ->with(['product:id,sku,name'])
            ->when(isset($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(isset($filters['product_id']), static fn (Builder $query) => $query->where('product_id', $filters['product_id']))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function find(string $id): CmmsReorderRequest
    {
        return CmmsReorderRequest::query()->with(['product:id,sku,name'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CmmsReorderRequest
    {
        $part = CmmsSparePart::query()->findOrFail($data['spare_part_id']);

        return $this->raise($part, (float) $data['quantity'], ReorderTrigger::Manual, null, $userId, $data['notes'] ?? null, false)
            ?? throw CmmsRuleViolation::because('REORDER_ALREADY_PENDING');
    }

    /**
     * Raises the missing reorder requests of the spare parts under their threshold (all of them or the ones of one product).
     *
     * @return list<CmmsReorderRequest>
     */
    public function evaluate(?string $productId = null, ?string $workOrderId = null, ReorderTrigger $trigger = ReorderTrigger::Threshold): array
    {
        $parts = CmmsSparePart::query()
            ->when($productId !== null, static fn (Builder $query) => $query->where('product_id', $productId))
            ->where(static fn (Builder $query) => $query->where('reorder_point', '>', 0)->orWhere('min_stock', '>', 0)->orWhere('safety_stock', '>', 0))
            ->get();

        $created = [];

        foreach ($parts->groupBy(static fn (CmmsSparePart $part): string => $part->product_id.'|'.$part->warehouse_id) as $group) {
            $onHand = $this->stock->onHand([(string) $group->first()->product_id], $group->first()->warehouse_id !== null ? (string) $group->first()->warehouse_id : null)[(string) $group->first()->product_id] ?? 0.0;
            $due = $group->filter(fn (CmmsSparePart $part): bool => $this->classifier->needsReorder($onHand, (float) $part->reorder_point, (float) $part->min_stock, (float) $part->safety_stock));

            if ($due->isEmpty()) {
                continue;
            }

            $part = $due->sortByDesc(static fn (CmmsSparePart $candidate): float => (float) $candidate->reorder_quantity)->first();
            $request = $this->raise($part, $this->quantityFor($due, $onHand), $trigger, $workOrderId, null, null, true, $onHand);

            if ($request !== null) {
                $created[] = $request;
            }
        }

        return $created;
    }

    /** Approves a pending request and, by default, turns it into a draft purchase requisition of the procurement module. */
    public function approve(string $id, string $userId, bool $convert = true): CmmsReorderRequest
    {
        return DB::transaction(function () use ($id, $userId, $convert): CmmsReorderRequest {
            $request = CmmsReorderRequest::query()->lockForUpdate()->findOrFail($id);

            if ($request->status !== ReorderStatus::Pending) {
                throw CmmsRuleViolation::because('REORDER_NOT_PENDING');
            }

            $request->forceFill(['status' => ReorderStatus::Approved, 'decided_by' => $userId, 'decided_at' => now()])->save();

            if ($convert) {
                $this->convert($request, $userId);
            }

            return $this->find((string) $request->id);
        });
    }

    public function reject(string $id, string $userId, ?string $reason): CmmsReorderRequest
    {
        $request = CmmsReorderRequest::query()->findOrFail($id);

        if ($request->status !== ReorderStatus::Pending) {
            throw CmmsRuleViolation::because('REORDER_NOT_PENDING');
        }

        $request->forceFill([
            'status' => ReorderStatus::Rejected,
            'decided_by' => $userId,
            'decided_at' => now(),
            'notes' => $reason !== null && $reason !== '' ? trim(($request->notes !== null ? $request->notes."\n" : '').$reason) : $request->notes,
        ])->save();

        return $this->find($id);
    }

    /** Converts an approved request that was not converted yet. */
    public function convert(CmmsReorderRequest $request, string $userId): CmmsReorderRequest
    {
        if ($request->status !== ReorderStatus::Approved) {
            throw CmmsRuleViolation::because('REORDER_NOT_APPROVED');
        }

        $product = Product::withTrashed()->find($request->product_id);
        $part = $request->spare_part_id !== null ? CmmsSparePart::query()->find($request->spare_part_id) : null;
        $leadDays = (int) ($part->lead_time_days ?? 0);

        $requisitionId = $this->requisitions->createDraft(
            requestorUserId: $userId,
            title: 'CMMS '.$request->number,
            requiredBy: now()->addDays(max(1, $leadDays))->toDateString(),
            lines: [[
                'product_id' => (string) $request->product_id,
                'description' => trim(($product->sku ?? '').' '.($product->name ?? '')),
                'quantity' => (float) $request->quantity,
                'uom' => 'PCE',
                'unit_price' => (float) ($product->cost_price ?? 0),
                'supplier_id' => $part?->supplier_id !== null ? (string) $part->supplier_id : null,
            ]],
            notes: 'CMMS reorder request '.$request->number,
        );

        $request->forceFill(['status' => ReorderStatus::Converted, 'purchase_requisition_id' => $requisitionId])->save();

        return $request;
    }

    /**
     * @param  Collection<int, CmmsSparePart>  $due
     */
    private function quantityFor(Collection $due, float $onHand): float
    {
        $fixed = (float) $due->max(static fn (CmmsSparePart $part): float => (float) $part->reorder_quantity);

        if ($fixed > 0) {
            return $fixed;
        }

        $target = (float) $due->max(static fn (CmmsSparePart $part): float => max((float) $part->reorder_point, (float) $part->min_stock, (float) $part->recommended_quantity));

        return max(1.0, round($target - $onHand, 4));
    }

    private function raise(CmmsSparePart $part, float $quantity, ReorderTrigger $trigger, ?string $workOrderId, ?string $userId, ?string $notes, bool $skipWhenOpen, ?float $onHand = null): ?CmmsReorderRequest
    {
        $open = CmmsReorderRequest::query()
            ->where('product_id', $part->product_id)
            ->where('status', ReorderStatus::Pending->value)
            ->when($part->warehouse_id !== null, static fn (Builder $query) => $query->where('warehouse_id', $part->warehouse_id))
            ->exists();

        if ($open && $skipWhenOpen) {
            return null;
        }

        if ($open) {
            throw CmmsRuleViolation::because('REORDER_ALREADY_PENDING');
        }

        $request = CmmsReorderRequest::query()->create([
            'number' => $this->numbers->next(CmmsReorderRequest::class, 'RR'),
            'spare_part_id' => $part->id,
            'product_id' => $part->product_id,
            'warehouse_id' => $part->warehouse_id,
            'quantity' => $quantity,
            'status' => ReorderStatus::Pending,
            'trigger' => $trigger,
            'work_order_id' => $workOrderId,
            'requested_by' => $userId,
            'notes' => $notes,
        ]);

        $this->notify($request, $onHand ?? ($this->stock->onHand([(string) $part->product_id], $part->warehouse_id !== null ? (string) $part->warehouse_id : null)[(string) $part->product_id] ?? 0.0));

        return $request->load('product:id,sku,name');
    }

    private function notify(CmmsReorderRequest $request, float $onHand): void
    {
        try {
            $tenant = $this->tenantContext->getTenant() ?? Tenant::query()->find($request->tenant_id);
            $recipients = $tenant?->users()->wherePivotIn('role', self::MANAGER_ROLES)->get();

            if ($recipients === null || $recipients->isEmpty()) {
                return;
            }

            $product = Product::withTrashed()->find($request->product_id);

            Notification::send($recipients, new SparePartReorderNotification(
                requestId: (string) $request->id,
                requestNumber: (string) $request->number,
                productName: (string) $product?->name,
                productSku: (string) $product?->sku,
                quantity: (float) $request->quantity,
                onHand: $onHand,
                trigger: $request->trigger->value,
            ));
        } catch (Throwable $exception) {
            Log::warning('CMMS reorder notification failed.', ['request_id' => (string) $request->id, 'reason' => $exception->getMessage()]);
        }
    }
}
