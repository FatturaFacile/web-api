<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\SafeHarbourVerdict;
use Modules\FxHedgingTreasury\Domain\Enums\PoolingType;
use Modules\FxHedgingTreasury\Domain\Enums\PoolStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourEnforcement;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\RateRuleCalculator;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CashPoolRepository;
use Modules\FxHedgingTreasury\Models\DailySweepJournalEntry;
use Modules\FxHedgingTreasury\Models\GroupCashPoolParticipant;
use Modules\FxHedgingTreasury\Models\GroupCashPoolStructure;
use Modules\FxHedgingTreasury\Models\IntercompanyScalarLedger;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Group cash pool structures: the pool with its master account and rate rules, its participants, and the hierarchy tree with balances, pooling mode and
 * the ESTV safe harbour badge of every participant.
 */
final readonly class CashPoolService
{
    private const string DAY = '0.0027397260';

    public function __construct(
        private CashPoolRepository $pools,
        private SafeHarbourService $safeHarbour,
        private ComplianceStrategyResolver $strategies,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, GroupCashPoolStructure>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->pools->paginate($filters, $perPage);
    }

    public function find(string $id): GroupCashPoolStructure
    {
        return $this->pools->find($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): GroupCashPoolStructure
    {
        $attributes = $this->poolAttributes($data);
        $holdingJurisdiction = $this->safeHarbour->companyJurisdiction((string) $attributes['group_holding_company_id']);

        if (! $this->strategies->supports($holdingJurisdiction)) {
            throw FxHedgingException::because('unsupported_jurisdiction', ['jurisdiction' => $holdingJurisdiction]);
        }

        $this->assertHeaderAccount((string) $attributes['header_master_account_id'], (string) $attributes['currency']);

        $code = ! empty($data['pool_code']) ? (string) $data['pool_code'] : sprintf('POOL-%04d', GroupCashPoolStructure::query()->withTrashed()->count() + 1);

        if (GroupCashPoolStructure::query()->withTrashed()->where('pool_code', $code)->exists()) {
            throw FxHedgingException::because('pool_code_taken', ['code' => $code], 409);
        }

        return GroupCashPoolStructure::query()->create($attributes + ['pool_code' => $code, 'status' => PoolStatus::Draft->value, 'created_by' => $actorId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): GroupCashPoolStructure
    {
        $pool = $this->pools->find($id);

        if ($pool->status === PoolStatus::Closed) {
            throw FxHedgingException::because('pool_closed');
        }

        $merged = array_merge([
            'group_holding_company_id' => $pool->group_holding_company_id, 'pool_name' => $pool->pool_name, 'currency' => $pool->currency,
            'header_master_account_id' => $pool->header_master_account_id, 'pooling_type' => $pool->pooling_type->value, 'target_balance_amount' => $pool->target_balance_amount,
            'intercompany_lending_rate_rule' => $pool->intercompany_lending_rate_rule, 'intercompany_borrowing_rate_rule' => $pool->intercompany_borrowing_rate_rule,
            'day_count_convention' => $pool->day_count_convention->value, 'quarter_liquidation_schedule' => $pool->quarter_liquidation_schedule,
            'safe_harbour_enforcement' => $pool->safe_harbour_enforcement->value,
        ], $data);

        $attributes = $this->poolAttributes($merged);

        if ((string) $attributes['currency'] !== (string) $pool->currency && $this->hasHistory($pool)) {
            throw FxHedgingException::because('pool_currency_locked');
        }

        $this->assertHeaderAccount((string) $attributes['header_master_account_id'], (string) $attributes['currency']);
        $pool->forceFill($attributes)->save();

        return $pool->refresh();
    }

    /**
     * Activates the pool: it needs a participant, and with the "block" enforcement every participant rate must be inside the ESTV safe harbour.
     *
     * @return array{pool: GroupCashPoolStructure, compliance: array<string, mixed>}
     */
    public function activate(string $id, ?string $actorId): array
    {
        $pool = $this->pools->find($id);

        if (! in_array($pool->status, [PoolStatus::Draft, PoolStatus::Suspended], true)) {
            throw FxHedgingException::because('pool_not_activatable', ['status' => $pool->status->value]);
        }

        $participants = $this->pools->participants((string) $pool->getKey(), true);

        if ($participants->isEmpty()) {
            throw FxHedgingException::because('pool_without_participants');
        }

        $compliance = $this->poolCompliance($pool, $participants->all(), CarbonImmutable::today());
        $breaches = array_values(array_filter($compliance, static fn (array $row): bool => $row['status'] === SafeHarbourStatus::Breach->value));
        $block = $pool->safe_harbour_enforcement === SafeHarbourEnforcement::Block && $breaches !== [];

        foreach ($participants as $participant) {
            foreach (['lending', 'borrowing'] as $leg) {
                $row = $compliance[(string) $participant->getKey()][$leg] ?? null;

                if ($row !== null && in_array($row['status'], [SafeHarbourStatus::Breach->value, SafeHarbourStatus::MissingRate->value], true)) {
                    $this->safeHarbour->record('cash_pool_participant', (string) $participant->getKey(), $this->toVerdict($row), $block, ['pool_id' => (string) $pool->getKey(), 'leg' => $leg, 'event' => 'activation'], $actorId);
                }
            }
        }

        if ($block) {
            throw FxHedgingException::because('safe_harbour_breach_blocked', ['participants' => count($breaches)]);
        }

        $pool->forceFill(['status' => PoolStatus::Active->value])->save();

        return ['pool' => $pool, 'compliance' => $compliance];
    }

    public function setStatus(string $id, PoolStatus $status): GroupCashPoolStructure
    {
        $pool = $this->pools->find($id);

        if ($pool->status === PoolStatus::Closed) {
            throw FxHedgingException::because('pool_closed');
        }

        $pool->forceFill(['status' => $status->value])->save();

        return $pool;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function addParticipant(string $poolId, array $data, ?string $actorId): GroupCashPoolParticipant
    {
        $pool = $this->pools->find($poolId);
        $companyId = (string) $data['subsidiary_company_id'];
        $accountId = (string) $data['subsidiary_bank_account_id'];
        $companies = $this->pools->companies([$companyId]);
        $accounts = $this->pools->accounts([$accountId]);

        if (! isset($companies[$companyId])) {
            throw FxHedgingException::because('company_not_found', [], 404);
        }

        if (! isset($accounts[$accountId])) {
            throw FxHedgingException::because('bank_account_not_found', [], 404);
        }

        if ($accounts[$accountId]['currency'] !== $pool->currency) {
            throw FxHedgingException::because('participant_currency_mismatch', ['expected' => $pool->currency, 'actual' => $accounts[$accountId]['currency']]);
        }

        if ($accountId === (string) $pool->header_master_account_id) {
            throw FxHedgingException::because('participant_is_master_account');
        }

        if (GroupCashPoolParticipant::query()->where('pool_id', $pool->getKey())->where('subsidiary_bank_account_id', $accountId)->exists()) {
            throw FxHedgingException::because('participant_already_in_pool', [], 409);
        }

        $this->assertBand($data['target_floor'] ?? null, $data['target_ceiling'] ?? null);

        return GroupCashPoolParticipant::query()->create([
            'pool_id' => $pool->getKey(),
            'subsidiary_company_id' => $companyId,
            'subsidiary_bank_account_id' => $accountId,
            'intercompany_current_account_id' => $data['intercompany_current_account_id'] ?? null,
            'jurisdiction' => strtoupper((string) ($data['jurisdiction'] ?? $companies[$companyId]['country'])),
            'target_floor' => isset($data['target_floor']) ? Dec::money((string) $data['target_floor']) : null,
            'target_ceiling' => isset($data['target_ceiling']) ? Dec::money((string) $data['target_ceiling']) : null,
            'is_active' => (bool) ($data['is_active'] ?? true),
            'created_by' => $actorId,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateParticipant(string $poolId, string $participantId, array $data): GroupCashPoolParticipant
    {
        $participant = $this->pools->findParticipant($poolId, $participantId);
        $floor = array_key_exists('target_floor', $data) ? $data['target_floor'] : $participant->target_floor;
        $ceiling = array_key_exists('target_ceiling', $data) ? $data['target_ceiling'] : $participant->target_ceiling;
        $this->assertBand($floor, $ceiling);

        $participant->forceFill([
            'intercompany_current_account_id' => array_key_exists('intercompany_current_account_id', $data) ? $data['intercompany_current_account_id'] : $participant->intercompany_current_account_id,
            'jurisdiction' => isset($data['jurisdiction']) ? strtoupper((string) $data['jurisdiction']) : $participant->jurisdiction,
            'target_floor' => $floor === null ? null : Dec::money((string) $floor),
            'target_ceiling' => $ceiling === null ? null : Dec::money((string) $ceiling),
            'is_active' => (bool) ($data['is_active'] ?? $participant->is_active),
        ])->save();

        return $participant;
    }

    public function removeParticipant(string $poolId, string $participantId): void
    {
        $participant = $this->pools->findParticipant($poolId, $participantId);

        if (IntercompanyScalarLedger::query()->where('participant_id', $participant->getKey())->exists() || DailySweepJournalEntry::query()->where('participant_id', $participant->getKey())->exists()) {
            throw FxHedgingException::because('participant_has_history');
        }

        $participant->delete();
    }

    /**
     * The hierarchy of the pool for the tree view: the holding master account at the root and the participants with their balances and badges.
     *
     * @return array<string, mixed>
     */
    public function tree(string $id, CarbonImmutable $date): array
    {
        $pool = $this->pools->find($id);
        $participants = $this->pools->participants((string) $pool->getKey());
        $accountIds = [(string) $pool->header_master_account_id, ...$participants->pluck('subsidiary_bank_account_id')->map(static fn (mixed $v): string => (string) $v)->all()];
        $companyIds = [(string) $pool->group_holding_company_id, ...$participants->pluck('subsidiary_company_id')->map(static fn (mixed $v): string => (string) $v)->all()];
        $accounts = $this->pools->accounts($accountIds);
        $companies = $this->pools->companies($companyIds);
        $compliance = $this->poolCompliance($pool, $participants->all(), $date);
        $master = $accounts[(string) $pool->header_master_account_id] ?? null;
        $children = [];
        $total = '0';
        $breaches = 0;

        foreach ($participants as $participant) {
            $account = $accounts[(string) $participant->subsidiary_bank_account_id] ?? null;
            $company = $companies[(string) $participant->subsidiary_company_id] ?? null;
            $row = $compliance[(string) $participant->getKey()];
            $total = Dec::add($total, $account['balance'] ?? '0');
            $breaches += $row['status'] === SafeHarbourStatus::Breach->value ? 1 : 0;

            $children[] = [
                'participant_id' => (string) $participant->getKey(),
                'company_id' => (string) $participant->subsidiary_company_id,
                'company_name' => $company['name'] ?? null,
                'jurisdiction' => (string) $participant->jurisdiction,
                'bank_account_id' => (string) $participant->subsidiary_bank_account_id,
                'iban' => $account['iban'] ?? null,
                'bank_name' => $account['bank_name'] ?? null,
                'balance' => Dec::money($account['balance'] ?? '0'),
                'intercompany_balance' => $this->pools->intercompanyBalance((string) $participant->getKey(), $date->toDateString()),
                'target_floor' => $participant->target_floor === null ? null : (string) $participant->target_floor,
                'target_ceiling' => $participant->target_ceiling === null ? null : (string) $participant->target_ceiling,
                'is_active' => $participant->is_active,
                'safe_harbour' => $row,
            ];
        }

        return [
            'pool' => [
                'id' => (string) $pool->getKey(), 'pool_code' => $pool->pool_code, 'pool_name' => $pool->pool_name, 'currency' => $pool->currency, 'status' => $pool->status->value,
                'pooling_type' => $pool->pooling_type->value, 'target_balance_amount' => (string) $pool->target_balance_amount, 'day_count_convention' => $pool->day_count_convention->value,
                'safe_harbour_enforcement' => $pool->safe_harbour_enforcement->value,
                'lending_rate' => RateRuleCalculator::effective($pool->intercompany_lending_rate_rule),
                'borrowing_rate' => RateRuleCalculator::effective($pool->intercompany_borrowing_rate_rule),
            ],
            'as_of' => $date->toDateString(),
            'root' => [
                'company_id' => (string) $pool->group_holding_company_id,
                'company_name' => $companies[(string) $pool->group_holding_company_id]['name'] ?? null,
                'jurisdiction' => $companies[(string) $pool->group_holding_company_id]['country'] ?? null,
                'bank_account_id' => (string) $pool->header_master_account_id,
                'iban' => $master['iban'] ?? null,
                'bank_name' => $master['bank_name'] ?? null,
                'balance' => Dec::money($master['balance'] ?? '0'),
                'children' => $children,
            ],
            'totals' => ['participants_balance' => Dec::money($total), 'pool_balance' => Dec::money(Dec::add($total, $master['balance'] ?? '0')), 'safe_harbour_breaches' => $breaches],
        ];
    }

    /**
     * Safe harbour status of the lending and the borrowing rate of every participant. The principal of a leg is the intercompany balance when it has the
     * direction of the leg (otherwise a notional unit, so the status is known before any money moves).
     *
     * @param  list<GroupCashPoolParticipant>  $participants
     * @return array<string, array{status: string, lending: array<string, string|null>|null, borrowing: array<string, string|null>|null}>
     */
    public function poolCompliance(GroupCashPoolStructure $pool, array $participants, CarbonImmutable $date): array
    {
        $result = [];

        foreach ($participants as $participant) {
            $balance = $this->pools->intercompanyBalance((string) $participant->getKey(), $date->toDateString());
            $lending = $this->safeHarbour->checkLeg($pool, $participant, Dec::isPositive($balance) ? $balance : '1', self::DAY, $date);
            $borrowing = $this->safeHarbour->checkLeg($pool, $participant, Dec::isNegative($balance) ? $balance : '-1', self::DAY, $date);
            $legs = ['lending' => $lending['verdict'] ?? null, 'borrowing' => $borrowing['verdict'] ?? null];
            $statuses = array_map(static fn ($verdict): string => $verdict === null ? SafeHarbourStatus::NotApplicable->value : $verdict->status->value, $legs);

            $result[(string) $participant->getKey()] = [
                'status' => $this->worst(array_values($statuses)),
                'lending' => $legs['lending']?->toArray(),
                'borrowing' => $legs['borrowing']?->toArray(),
            ];
        }

        return $result;
    }

    /**
     * @param  list<string>  $statuses
     */
    public function worst(array $statuses): string
    {
        foreach ([SafeHarbourStatus::Breach, SafeHarbourStatus::MissingRate, SafeHarbourStatus::Compliant] as $status) {
            if (in_array($status->value, $statuses, true)) {
                return $status->value;
            }
        }

        return SafeHarbourStatus::NotApplicable->value;
    }

    /**
     * @param  array<string, string|null>  $row
     */
    private function toVerdict(array $row): SafeHarbourVerdict
    {
        return new SafeHarbourVerdict(
            SafeHarbourStatus::from((string) $row['status']), (string) $row['applied_rate'], $row['reference_rate'], $row['delta'], (string) $row['hidden_distribution_base'],
            (string) $row['withholding_tax_rate'], (string) $row['withholding_tax_amount'], (string) $row['withholding_tax_grossed_up'], (string) $row['message_code'], $row['circular_reference'],
        );
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function poolAttributes(array $data): array
    {
        $type = PoolingType::from((string) $data['pooling_type']);
        $target = Dec::money((string) ($data['target_balance_amount'] ?? '0'));

        if ($type === PoolingType::TargetBalancing && Dec::isNegative($target)) {
            throw FxHedgingException::because('target_balance_invalid');
        }

        return [
            'group_holding_company_id' => (string) $data['group_holding_company_id'],
            'pool_name' => (string) $data['pool_name'],
            'currency' => strtoupper((string) $data['currency']),
            'header_master_account_id' => (string) $data['header_master_account_id'],
            'pooling_type' => $type->value,
            'target_balance_amount' => $target,
            'intercompany_lending_rate_rule' => $this->rule((array) $data['intercompany_lending_rate_rule']),
            'intercompany_borrowing_rate_rule' => $this->rule((array) $data['intercompany_borrowing_rate_rule']),
            'day_count_convention' => (string) ($data['day_count_convention'] ?? 'act_360'),
            'quarter_liquidation_schedule' => $data['quarter_liquidation_schedule'] ?? ['frequency' => 'calendar_quarter'],
            'safe_harbour_enforcement' => (string) ($data['safe_harbour_enforcement'] ?? SafeHarbourEnforcement::Warn->value),
        ];
    }

    /**
     * @param  array<string, mixed>  $rule
     * @return array<string, mixed>
     */
    private function rule(array $rule): array
    {
        $normalised = [
            'reference_rate' => (string) ($rule['reference_rate'] ?? 'FIXED'),
            'reference_rate_percent' => Dec::round((string) ($rule['reference_rate_percent'] ?? '0'), 4),
            'spread_bps' => (int) ($rule['spread_bps'] ?? 0),
        ];

        if (isset($rule['floor_percent']) && $rule['floor_percent'] !== '') {
            $normalised['floor_percent'] = Dec::round((string) $rule['floor_percent'], 4);
        }

        return $normalised;
    }

    private function assertHeaderAccount(string $accountId, string $currency): void
    {
        $accounts = $this->pools->accounts([$accountId]);

        if (! isset($accounts[$accountId])) {
            throw FxHedgingException::because('bank_account_not_found', [], 404);
        }

        if ($accounts[$accountId]['currency'] !== strtoupper($currency)) {
            throw FxHedgingException::because('header_currency_mismatch', ['expected' => strtoupper($currency), 'actual' => $accounts[$accountId]['currency']]);
        }
    }

    private function assertBand(mixed $floor, mixed $ceiling): void
    {
        if ($floor !== null && $ceiling !== null && Dec::cmp((string) $floor, (string) $ceiling) > 0) {
            throw FxHedgingException::because('participant_band_invalid');
        }
    }

    private function hasHistory(GroupCashPoolStructure $pool): bool
    {
        return IntercompanyScalarLedger::query()->where('pool_id', $pool->getKey())->exists();
    }
}
