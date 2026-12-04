<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\QuoteStatus;
use Modules\ElectronicsRepair\Domain\Enums\RmaStatus;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Services\UnclaimedReminderPolicy;
use Modules\ElectronicsRepair\Models\BuybackRecord;
use Modules\ElectronicsRepair\Models\DealerAccount;
use Modules\ElectronicsRepair\Models\DealerOrder;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\RmaClaim;
use Modules\ElectronicsRepair\Models\WipeLog;

/**
 * Read models of the repair shop: tickets and the kanban board, the dashboard figures, parts and RMA claims, loaners, dealers, buybacks
 * and the unclaimed devices.
 *
 * @phpstan-type Filters array<string, mixed>
 */
final class RepairQueries
{
    /**
     * @param  Filters  $filters  status, search, dealer_id, express
     * @return LengthAwarePaginator<int, RepairTicket>
     */
    public function tickets(array $filters, int $perPage): LengthAwarePaginator
    {
        return RepairTicket::query()->with(['loaner:id,label'])
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->when($filters['dealer_id'] ?? null, static fn (Builder $q, string $v) => $q->where('b2b_dealer_account_id', $v))
            ->when(filter_var($filters['express'] ?? false, FILTER_VALIDATE_BOOLEAN), static fn (Builder $q) => $q->whereNotNull('promised_minutes'))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['ticket_number', 'customer_name', 'customer_phone', 'imei_or_serial', 'device_model'], $v))
            ->orderByDesc('intake_at')
            ->paginate($perPage);
    }

    public function ticket(string $id): RepairTicket
    {
        return RepairTicket::query()->with(['checklists', 'parts.rmaClaim', 'quoteUpdates', 'loaner', 'dealer'])->findOrFail($id);
    }

    /**
     * Open tickets grouped by status, oldest first: the columns of the technician board.
     *
     * @return array<string, Collection<int, RepairTicket>>
     */
    public function board(): array
    {
        $open = RepairTicket::query()->with(['loaner:id,label'])
            ->whereIn('status', array_map(static fn (TicketStatus $status): string => $status->value, array_filter(TicketStatus::cases(), static fn (TicketStatus $status): bool => $status->isOpen())))
            ->orderBy('intake_at')->limit(500)->get();
        $columns = [];

        foreach (TicketStatus::cases() as $status) {
            if ($status->isOpen()) {
                $columns[$status->value] = $open->where('status', $status)->values();
            }
        }

        return $columns;
    }

    /**
     * @return array<string, mixed>
     */
    public function stats(): array
    {
        $now = Carbon::now();
        $byStatus = RepairTicket::query()->selectRaw('status, count(*) as total')->groupBy('status')->pluck('total', 'status');
        $counts = [];

        foreach (TicketStatus::cases() as $status) {
            $counts[$status->value] = (int) ($byStatus[$status->value] ?? 0);
        }

        $policy = new UnclaimedReminderPolicy(array_map('intval', (array) config('erepair.unclaimed_reminder_days')));
        $unclaimed = RepairTicket::query()->where('status', TicketStatus::READY_FOR_PICKUP->value)->whereNotNull('ready_at')->get()
            ->filter(static fn (RepairTicket $ticket): bool => $policy->reachedSteps($ticket->ready_at, $now) !== [])->count();

        return [
            'tickets_by_status' => $counts,
            'express_overdue' => RepairTicket::query()->whereNotNull('promised_minutes')->whereIn('status', [TicketStatus::INTAKE->value, TicketStatus::IN_PROGRESS->value, TicketStatus::IN_MICROSOLDERING->value, TicketStatus::WAITING_PARTS->value])->where('estimated_completion_at', '<', $now)->count(),
            'pending_quotes' => RepairTicket::query()->whereHas('quoteUpdates', static fn (Builder $q) => $q->where('status', QuoteStatus::PENDING->value))->count(),
            'low_stock_parts' => PartVariant::query()->where('is_active', true)->whereColumn('stock_quantity', '<=', 'reorder_level')->count(),
            'open_rma' => RmaClaim::query()->whereIn('status', [RmaStatus::OPEN->value, RmaStatus::SHIPPED->value])->count(),
            'loaners_available' => LoanerDevice::query()->where('is_active', true)->whereNull('current_ticket_id')->count(),
            'loaners_out' => LoanerDevice::query()->whereNotNull('current_ticket_id')->count(),
            'unclaimed_devices' => $unclaimed,
            'credentials_held' => RepairTicket::query()->where(static fn (Builder $q) => $q->whereNotNull('ephemeral_encrypted_passcode')->orWhereNotNull('ephemeral_encrypted_pattern'))->count(),
        ];
    }

    /**
     * @param  Filters  $filters  device_model, quality_tier, search, low_stock
     * @return LengthAwarePaginator<int, PartVariant>
     */
    public function variants(array $filters, int $perPage): LengthAwarePaginator
    {
        return PartVariant::query()
            ->when($filters['device_model'] ?? null, static fn (Builder $q, string $v) => $q->where('device_model', $v))
            ->when($filters['quality_tier'] ?? null, static fn (Builder $q, string $v) => $q->where('quality_tier', $v))
            ->when(filter_var($filters['low_stock'] ?? false, FILTER_VALIDATE_BOOLEAN), static fn (Builder $q) => $q->whereColumn('stock_quantity', '<=', 'reorder_level'))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['sku', 'barcode', 'part_name', 'device_model'], $v))
            ->orderBy('device_model')->orderBy('quality_tier')
            ->paginate($perPage);
    }

    /**
     * @param  Filters  $filters  status
     * @return LengthAwarePaginator<int, RmaClaim>
     */
    public function claims(array $filters, int $perPage): LengthAwarePaginator
    {
        return RmaClaim::query()->with('part.ticket:id,ticket_number')
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @return Collection<int, LoanerDevice>
     */
    public function loaners(): Collection
    {
        return LoanerDevice::query()->with('currentTicket:id,ticket_number,customer_name')->orderBy('label')->get();
    }

    /**
     * @param  Filters  $filters  search, is_active
     * @return LengthAwarePaginator<int, DealerAccount>
     */
    public function dealers(array $filters, int $perPage): LengthAwarePaginator
    {
        return DealerAccount::query()->withCount('orders')
            ->when(isset($filters['is_active']) && $filters['is_active'] !== '', static fn (Builder $q) => $q->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['name', 'vat_number', 'email'], $v))
            ->orderBy('name')->paginate($perPage);
    }

    /**
     * @param  Filters  $filters  dealer_id, status
     * @return LengthAwarePaginator<int, DealerOrder>
     */
    public function dealerOrders(array $filters, int $perPage): LengthAwarePaginator
    {
        return DealerOrder::query()->with('dealer:id,name')
            ->when($filters['dealer_id'] ?? null, static fn (Builder $q, string $v) => $q->where('dealer_account_id', $v))
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @param  Filters  $filters  search
     * @return LengthAwarePaginator<int, BuybackRecord>
     */
    public function buybacks(array $filters, int $perPage): LengthAwarePaginator
    {
        return BuybackRecord::query()
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['deed_number', 'seller_name', 'imei_or_serial', 'device_model'], $v))
            ->orderByDesc('purchased_at')->paginate($perPage);
    }

    /**
     * Devices ready for pickup, oldest first, with the days they wait and the reminders already sent.
     *
     * @return Collection<int, RepairTicket>
     */
    public function unclaimed(): Collection
    {
        return RepairTicket::query()->with(['reminders'])->where('status', TicketStatus::READY_FOR_PICKUP->value)->whereNotNull('ready_at')->orderBy('ready_at')->get();
    }

    /**
     * @return Collection<int, WipeLog>
     */
    public function wipeLogs(string $ticketId): Collection
    {
        RepairTicket::query()->findOrFail($ticketId);

        return WipeLog::query()->where('ticket_id', $ticketId)->orderBy('occurred_at')->get();
    }

    /**
     * @template TModel of Model
     *
     * @param  list<string>  $columns
     * @param  Builder<TModel>  $query
     * @return Builder<TModel>
     */
    private function like(Builder $query, array $columns, string $term): Builder
    {
        $needle = '%'.mb_strtolower($term).'%';

        return $query->where(static function (Builder $inner) use ($columns, $needle): void {
            foreach ($columns as $column) {
                $inner->orWhereRaw('LOWER('.$column.') LIKE ?', [$needle]);
            }
        });
    }
}
