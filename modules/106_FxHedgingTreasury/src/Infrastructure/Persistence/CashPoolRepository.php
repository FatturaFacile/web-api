<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Infrastructure\Persistence;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Services\TenantProfile;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\ValueObjects\PoolId;
use Modules\FxHedgingTreasury\Models\CashPoolLiquidation;
use Modules\FxHedgingTreasury\Models\DailySweepJournalEntry;
use Modules\FxHedgingTreasury\Models\GroupCashPoolParticipant;
use Modules\FxHedgingTreasury\Models\GroupCashPoolStructure;
use Modules\FxHedgingTreasury\Models\IntercompanyScalarLedger;

/**
 * Persistence of the group cash pool aggregate (tenant scoped by the model) and the account balances it works with.
 */
final readonly class CashPoolRepository
{
    public function __construct(private TenantProfile $profile) {}

    public function find(string|PoolId $id, bool $lock = false): GroupCashPoolStructure
    {
        $query = GroupCashPoolStructure::query();

        if ($lock) {
            $query->lockForUpdate();
        }

        return $query->find((string) $id) ?? throw FxHedgingException::because('pool_not_found', [], 404);
    }

    public function findParticipant(string $poolId, string $participantId): GroupCashPoolParticipant
    {
        return GroupCashPoolParticipant::query()->where('pool_id', $poolId)->find($participantId) ?? throw FxHedgingException::because('participant_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, GroupCashPoolStructure>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = GroupCashPoolStructure::query()->orderBy('pool_name');

        foreach (['status', 'pooling_type'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        return $query->paginate($perPage);
    }

    /**
     * @return Collection<int, GroupCashPoolParticipant>
     */
    public function participants(string $poolId, bool $activeOnly = false): Collection
    {
        $query = GroupCashPoolParticipant::query()->where('pool_id', $poolId)->orderBy('created_at')->orderBy('id');

        if ($activeOnly) {
            $query->where('is_active', true);
        }

        return $query->get();
    }

    /**
     * @param  list<string>  $accountIds
     * @return array<string, array{id: string, iban: string, bank_name: string, currency: string, balance: string}>
     */
    public function accounts(array $accountIds): array
    {
        $rows = DB::table('bank_accounts')->where('tenant_id', $this->profile->tenantId())->whereNull('deleted_at')->whereIn('id', $accountIds)->get(['id', 'iban', 'bank_name', 'currency', 'current_balance']);
        $accounts = [];

        foreach ($rows as $row) {
            $accounts[(string) $row->id] = [
                'id' => (string) $row->id, 'iban' => (string) $row->iban, 'bank_name' => (string) $row->bank_name,
                'currency' => strtoupper((string) $row->currency), 'balance' => (string) $row->current_balance,
            ];
        }

        return $accounts;
    }

    /**
     * @param  list<string>  $companyIds
     * @return array<string, array{id: string, name: string, country: string}>
     */
    public function companies(array $companyIds): array
    {
        $rows = DB::table('companies')->where('tenant_id', $this->profile->tenantId())->whereNull('deleted_at')->whereIn('id', $companyIds)->get(['id', 'legal_name', 'country']);
        $companies = [];

        foreach ($rows as $row) {
            $companies[(string) $row->id] = ['id' => (string) $row->id, 'name' => (string) $row->legal_name, 'country' => strtoupper((string) $row->country)];
        }

        return $companies;
    }

    /** Balance of the intercompany current account of a participant at the end of a value date (0 when it has no movement). */
    public function intercompanyBalance(string $participantId, string $onOrBefore): string
    {
        $balance = IntercompanyScalarLedger::query()->where('participant_id', $participantId)->whereDate('value_date', '<=', $onOrBefore)
            ->orderByDesc('value_date')->orderByDesc('id')->value('balance_after');

        return $balance === null ? '0.00' : (string) $balance;
    }

    public function hasMovementAfter(string $poolId, string $date): bool
    {
        return IntercompanyScalarLedger::query()->where('pool_id', $poolId)->whereDate('value_date', '>', $date)->exists();
    }

    /**
     * @return LengthAwarePaginator<int, DailySweepJournalEntry>
     */
    public function sweeps(string $poolId, ?string $date, int $perPage): LengthAwarePaginator
    {
        $query = DailySweepJournalEntry::query()->where('pool_id', $poolId)->orderByDesc('sweep_date')->orderByDesc('id');

        if ($date !== null) {
            $query->whereDate('sweep_date', $date);
        }

        return $query->paginate($perPage);
    }

    /**
     * @return Collection<int, CashPoolLiquidation>
     */
    public function liquidations(string $poolId): Collection
    {
        return CashPoolLiquidation::query()->where('pool_id', $poolId)->with('lines')->orderByDesc('fiscal_year')->orderByDesc('quarter')->get();
    }

    public function sweepExecuted(string $poolId, string $date): bool
    {
        return DailySweepJournalEntry::query()->where('pool_id', $poolId)->whereDate('sweep_date', $date)->where('status', 'executed')->exists();
    }
}
