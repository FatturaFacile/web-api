<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Models\Contact;
use App\Support\Database\TransactionLock;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\PackagingCompliance\Application\Commands\RecordReturnableMovementCommand;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Services\ReturnableAllocator;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * The returnable packaging ledger (vuoti a rendere / Leergut): deliveries, returns, adjustments and the containers billed as not returned. A delivery opens a
 * batch with its own return due date; returns and billings settle the oldest batch first.
 */
final class ReturnableLedgerService
{
    /**
     * The returned and billed quantities are also written on the delivery batch they settle: only the movements of their own (no delivered quantity) are
     * summed, or every return and billing would count twice.
     */
    private const string TOTALS = 'COALESCE(SUM(delivered_qty), 0) AS delivered, '
        .'COALESCE(SUM(CASE WHEN delivered_qty = 0 THEN returned_qty ELSE 0 END), 0) AS returned, '
        .'COALESCE(SUM(CASE WHEN delivered_qty = 0 THEN billed_qty ELSE 0 END), 0) AS billed';

    public function __construct(
        private readonly ReturnableAllocator $allocator,
        private readonly ComplianceStrategyResolver $strategies,
    ) {}

    /**
     * Records a movement of the ledger and settles the open batches it touches.
     */
    public function record(RecordReturnableMovementCommand $command): ReturnablePackagingLedgerEntry
    {
        $partner = Contact::query()->find($command->partnerId) ?? throw PackagingComplianceException::because('contact_not_found', [], 404);
        $type = ReturnableContainerType::query()->find($command->containerTypeId) ?? throw PackagingComplianceException::because('container_not_found', [], 404);

        if (! $type->is_active) {
            throw PackagingComplianceException::because('container_inactive');
        }

        if (Dec::isZero($command->quantity)) {
            throw PackagingComplianceException::because('quantity_required');
        }

        if ($command->movementType !== MovementType::Adjustment && Dec::cmp($command->quantity, '0') < 0) {
            throw PackagingComplianceException::because('quantity_positive');
        }

        return DB::transaction(function () use ($command, $partner, $type): ReturnablePackagingLedgerEntry {
            TransactionLock::acquire('packaging-ledger:'.$partner->id.':'.$type->id);

            $previous = $this->physicalBalance((string) $partner->id, (string) $type->id);
            $outgoing = $command->movementType === MovementType::DeliveryOut || ($command->movementType === MovementType::Adjustment && Dec::isPositive($command->quantity));

            return $outgoing
                ? $this->delivery($command, $type, $previous)
                : $this->returned($command, $type, $previous);
        });
    }

    /**
     * Physical quantity of a container type at a partner: delivered - returned - billed.
     */
    public function physicalBalance(string $partnerId, string $containerTypeId): string
    {
        $row = ReturnablePackagingLedgerEntry::query()
            ->where('partner_id', $partnerId)
            ->where('container_type_id', $containerTypeId)
            ->selectRaw(self::TOTALS)
            ->first();

        return Dec::sub(Dec::sub($this->num($row?->getAttribute('delivered')), $this->num($row?->getAttribute('returned'))), $this->num($row?->getAttribute('billed')));
    }

    /**
     * Open delivery batches of a partner and container type, oldest due date first.
     *
     * @return Collection<int, ReturnablePackagingLedgerEntry>
     */
    public function openBatches(string $partnerId, string $containerTypeId, bool $lock = false): Collection
    {
        $query = ReturnablePackagingLedgerEntry::query()
            ->where('partner_id', $partnerId)
            ->where('container_type_id', $containerTypeId)
            ->whereIn('movement_type', [MovementType::DeliveryOut->value, MovementType::Adjustment->value])
            ->where('delivered_qty', '>', 0)
            ->where('open_unreturned_qty', '>', 0)
            ->orderBy('due_return_date')
            ->orderBy('document_date')
            ->orderBy('created_at')
            ->orderBy('id');

        if ($lock) {
            $query->lockForUpdate();
        }

        return $query->get();
    }

    /**
     * Applies a quantity to the open batches (first in, first out) as returned or billed; the batches are updated.
     *
     * @param  Collection<int, ReturnablePackagingLedgerEntry>  $batches
     * @return array{allocations: array<string, string>, remainder: string}
     */
    public function settle(Collection $batches, string $quantity, bool $billed, ?string $invoiceId = null): array
    {
        $plan = $this->allocator->allocate(
            $batches->map(static fn (ReturnablePackagingLedgerEntry $batch): array => ['id' => (string) $batch->id, 'open' => (string) $batch->open_unreturned_qty])->all(),
            $quantity,
        );

        foreach ($batches as $batch) {
            $taken = $plan['allocations'][(string) $batch->id] ?? null;

            if ($taken === null) {
                continue;
            }

            $returned = $billed ? (string) $batch->returned_qty : Dec::add((string) $batch->returned_qty, $taken);
            $billedQty = $billed ? Dec::add((string) $batch->billed_qty, $taken) : (string) $batch->billed_qty;

            $batch->forceFill([
                'returned_qty' => $returned,
                'billed_qty' => $billedQty,
                'open_unreturned_qty' => Dec::sub(Dec::sub((string) $batch->delivered_qty, $returned), $billedQty),
                'billing_status' => $this->allocator->statusOf((string) $batch->delivered_qty, $returned, $billedQty)->value,
                'billed_invoice_id' => $billed ? $invoiceId : $batch->billed_invoice_id,
            ])->save();
        }

        return $plan;
    }

    /**
     * Batches past their return date with containers still out, of customers.
     *
     * @return Collection<int, ReturnablePackagingLedgerEntry>
     */
    public function overdueBatches(string $referenceDate, ?string $partnerId = null): Collection
    {
        return ReturnablePackagingLedgerEntry::query()
            ->where('partner_role', 'CUSTOMER')
            ->whereIn('movement_type', [MovementType::DeliveryOut->value, MovementType::Adjustment->value])
            ->where('open_unreturned_qty', '>', 0)
            ->whereDate('due_return_date', '<', $referenceDate)
            ->when($partnerId !== null, static fn (Builder $query) => $query->where('partner_id', $partnerId))
            ->orderBy('partner_id')
            ->orderBy('container_type_id')
            ->orderBy('due_return_date')
            ->orderBy('created_at')
            ->get();
    }

    /**
     * @param  array<string, mixed>  $filters  partner_id, partner_role, container_type_id, container_kind, billing_status, overdue, from, to, document_type, document_id
     */
    public function ledgerPage(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->filtered($filters)
            ->with(['partner', 'containerTypeModel'])
            ->orderByDesc('document_date')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * Balances by partner and container type with the deposit held and the overdue quantity.
     *
     * @param  array<string, mixed>  $filters
     * @return list<array<string, mixed>>
     */
    public function balances(array $filters, ?string $referenceDate = null): array
    {
        $today = $referenceDate ?? CarbonImmutable::now()->toDateString();

        $rows = $this->filtered($filters, false)
            ->selectRaw('partner_id, partner_role, container_type_id, MAX(container_type) AS container_kind, MAX(currency) AS currency, '.self::TOTALS)
            ->groupBy('partner_id', 'partner_role', 'container_type_id')
            ->get();

        $partners = Contact::query()->whereIn('id', $rows->pluck('partner_id')->unique()->all())->get()->keyBy('id');
        $types = ReturnableContainerType::query()->whereIn('id', $rows->pluck('container_type_id')->unique()->all())->get()->keyBy('id');

        $overdue = ReturnablePackagingLedgerEntry::query()
            ->whereIn('movement_type', [MovementType::DeliveryOut->value, MovementType::Adjustment->value])
            ->where('open_unreturned_qty', '>', 0)
            ->selectRaw('partner_id, container_type_id, partner_role, SUM(CASE WHEN due_return_date < ? THEN open_unreturned_qty ELSE 0 END) AS overdue, MIN(due_return_date) AS oldest', [$today])
            ->groupBy('partner_id', 'container_type_id', 'partner_role')
            ->get()
            ->keyBy(static fn ($row): string => $row->partner_id.'|'.$row->container_type_id.'|'.$row->partner_role);

        $balances = [];

        foreach ($rows as $row) {
            $type = $types->get($row->container_type_id);
            $open = Dec::sub(Dec::sub($this->num($row->getAttribute('delivered')), $this->num($row->getAttribute('returned'))), $this->num($row->getAttribute('billed')));
            $late = $overdue->get($row->partner_id.'|'.$row->container_type_id.'|'.$row->partner_role);
            $overdueQty = $late === null ? '0' : $this->num($late->getAttribute('overdue'));
            $held = Dec::isPositive($open) && $type !== null ? Dec::round(Dec::mul($open, (string) $type->deposit_unit_value), 2) : '0';

            if (! empty($filters['overdue']) && ! Dec::isPositive($overdueQty)) {
                continue;
            }

            $balances[] = [
                'partner_id' => (string) $row->partner_id,
                'partner_name' => $this->partnerName($partners->get($row->partner_id)),
                'partner_role' => (string) $row->partner_role,
                'container_type_id' => (string) $row->container_type_id,
                'container_code' => $type?->code,
                'container_name' => $type?->name,
                'container_type' => (string) $row->getAttribute('container_kind'),
                'delivered_qty' => (float) $this->num($row->getAttribute('delivered')),
                'returned_qty' => (float) $this->num($row->getAttribute('returned')),
                'billed_qty' => (float) $this->num($row->getAttribute('billed')),
                'open_qty' => (float) $open,
                'deposit_held' => (float) $held,
                'overdue_qty' => (float) $overdueQty,
                'oldest_due_date' => $late === null || $late->getAttribute('oldest') === null ? null : substr((string) $late->getAttribute('oldest'), 0, 10),
                'currency' => (string) ($type->currency ?? $row->currency),
            ];
        }

        usort($balances, static fn (array $a, array $b): int => [$b['overdue_qty'], $a['partner_name']] <=> [$a['overdue_qty'], $b['partner_name']]);

        return $balances;
    }

    public function partnerName(?Contact $contact): string
    {
        if ($contact === null) {
            return '';
        }

        $company = trim((string) $contact->company_name);

        return $company !== '' ? $company : trim($contact->first_name.' '.$contact->last_name);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<ReturnablePackagingLedgerEntry>
     */
    private function filtered(array $filters, bool $withOverdue = true): Builder
    {
        return ReturnablePackagingLedgerEntry::query()
            ->when(! empty($filters['partner_id']), static fn (Builder $query) => $query->where('partner_id', $filters['partner_id']))
            ->when(! empty($filters['partner_role']), static fn (Builder $query) => $query->where('partner_role', $filters['partner_role']))
            ->when(! empty($filters['container_type_id']), static fn (Builder $query) => $query->where('container_type_id', $filters['container_type_id']))
            ->when(! empty($filters['container_kind']), static fn (Builder $query) => $query->where('container_type', $filters['container_kind']))
            ->when(! empty($filters['billing_status']), static fn (Builder $query) => $query->where('billing_status', $filters['billing_status']))
            ->when(! empty($filters['from']), static fn (Builder $query) => $query->whereDate('document_date', '>=', $filters['from']))
            ->when(! empty($filters['to']), static fn (Builder $query) => $query->whereDate('document_date', '<=', $filters['to']))
            ->when(! empty($filters['document_type']), static fn (Builder $query) => $query->where('document_type', $filters['document_type']))
            ->when(! empty($filters['document_id']), static fn (Builder $query) => $query->where('document_id', $filters['document_id']))
            ->when($withOverdue && ! empty($filters['overdue']), static fn (Builder $query) => $query
                ->where('open_unreturned_qty', '>', 0)
                ->whereDate('due_return_date', '<', CarbonImmutable::now()->toDateString()));
    }

    private function delivery(RecordReturnableMovementCommand $command, ReturnableContainerType $type, string $previous): ReturnablePackagingLedgerEntry
    {
        $quantity = $command->quantity;
        $date = CarbonImmutable::parse($command->documentDate);
        $regime = $this->strategies->forTenant()?->depositRegime()->value;

        return ReturnablePackagingLedgerEntry::create([
            'partner_id' => $command->partnerId,
            'partner_role' => $command->partnerRole->value,
            'document_type' => $command->documentType,
            'document_id' => $command->documentId,
            'document_date' => $date->toDateString(),
            'due_return_date' => $date->addDays((int) $type->max_return_days)->toDateString(),
            'container_type_id' => (string) $type->id,
            'container_type' => $type->container_type,
            'movement_type' => $command->movementType->value,
            'delivered_qty' => $quantity,
            'returned_qty' => '0',
            'billed_qty' => '0',
            'open_unreturned_qty' => $quantity,
            'balance_at_partner' => Dec::add($previous, $quantity),
            'deposit_unit_value' => (string) $type->deposit_unit_value,
            'deposit_total_amount' => Dec::round(Dec::mul($quantity, (string) $type->deposit_unit_value), 4),
            'currency' => $type->currency,
            'vat_exempt_regime' => $regime,
            'billing_status' => BillingStatus::Open->value,
            'notes' => $command->notes,
            'created_by' => $command->userId,
        ]);
    }

    private function returned(RecordReturnableMovementCommand $command, ReturnableContainerType $type, string $previous): ReturnablePackagingLedgerEntry
    {
        $quantity = Dec::cmp($command->quantity, '0') < 0 ? Dec::sub('0', $command->quantity) : $command->quantity;
        $batches = $this->openBatches($command->partnerId, (string) $type->id, true);
        $this->settle($batches, $quantity, false);

        return ReturnablePackagingLedgerEntry::create([
            'partner_id' => $command->partnerId,
            'partner_role' => $command->partnerRole->value,
            'document_type' => $command->documentType,
            'document_id' => $command->documentId,
            'document_date' => CarbonImmutable::parse($command->documentDate)->toDateString(),
            'due_return_date' => null,
            'container_type_id' => (string) $type->id,
            'container_type' => $type->container_type,
            'movement_type' => $command->movementType->value,
            'delivered_qty' => '0',
            'returned_qty' => $quantity,
            'billed_qty' => '0',
            'open_unreturned_qty' => '0',
            'balance_at_partner' => Dec::sub($previous, $quantity),
            'deposit_unit_value' => (string) $type->deposit_unit_value,
            'deposit_total_amount' => Dec::round(Dec::mul($quantity, (string) $type->deposit_unit_value), 4),
            'currency' => $type->currency,
            'vat_exempt_regime' => $this->strategies->forTenant()?->depositRegime()->value,
            'billing_status' => BillingStatus::FullyReturned->value,
            'notes' => $command->notes,
            'created_by' => $command->userId,
        ]);
    }

    private function num(mixed $value): string
    {
        return Dec::of(is_numeric($value) ? number_format((float) $value, 4, '.', '') : '0');
    }
}
