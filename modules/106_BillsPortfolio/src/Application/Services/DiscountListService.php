<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\ListStatus;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\BillDiscountCalculator;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\BillDiscountList;
use Modules\BillsPortfolio\Models\BillDiscountListItem;
use Modules\BillsPortfolio\Models\PortfolioEffect;

/**
 * Bank presentation lists (distinte): discount (sconto), SBF, after collection and cheque deposit. A list is built as a draft (the effects are
 * reserved, the terms are calculated), presented to the bank (the effects change status, the Prima Nota is posted, the castelletto is drawn), the bank
 * credit is recorded, and the effects settle at their maturity (or at the value date of a cheque deposit), which closes the list.
 */
final class DiscountListService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly CastellettoService $castelletto,
        private readonly PortfolioPostingPlanner $planner,
        private readonly PortfolioLedgerPoster $poster,
        private readonly LifecycleRecorder $recorder,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  list_type, status, bank_account_id
     * @return LengthAwarePaginator<int, BillDiscountList>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = BillDiscountList::query()->with('bankAccount')->orderByDesc('presentation_date')->orderByDesc('batch_number');

        foreach (['list_type' => 'list_type', 'status' => 'status', 'bank_account_id' => 'company_bank_account_id'] as $filter => $column) {
            if (! empty($filters[$filter])) {
                $query->where($column, (string) $filters[$filter]);
            }
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): BillDiscountList
    {
        return BillDiscountList::query()->with(['bankAccount', 'items.effect.customer'])->find($id) ?? throw PortfolioException::because('list_not_found', [], 404);
    }

    /**
     * The terms of a list before it is created: per effect and in total, with the castelletto of the bank.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    public function quote(array $data): array
    {
        $plan = $this->plan($data, null);
        $bank = $this->castelletto->bank((string) $data['company_bank_account_id']);
        $type = $plan['type'];
        $castelletto = $type->usesCastelletto() ? $this->castelletto->snapshot($bank, $plan['totals']['exposure']) : $this->castelletto->snapshot($bank);

        return [
            'list_type' => $type->value,
            'presentation_date' => $plan['terms']['presentation_date'],
            'value_date' => $plan['value_date'],
            'currency' => $plan['currency'],
            'terms' => $plan['terms'],
            'totals' => $plan['totals'],
            'items' => $plan['rows'],
            'castelletto' => $castelletto + [
                'requested_amount' => $type->usesCastelletto() ? $plan['totals']['exposure'] : '0.00',
                'fits' => ! $type->usesCastelletto() || Money::compare($plan['totals']['exposure'], $this->castelletto->snapshot($bank)['available_amount']) <= 0,
            ],
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): BillDiscountList
    {
        return DB::transaction(function () use ($data, $userId): BillDiscountList {
            $plan = $this->plan($data, null, true);
            $type = $plan['type'];
            $tenantId = (string) $this->tenantContext->getTenantId();
            $terms = $plan['terms'];
            $number = (int) BillDiscountList::query()->withTrashed()->max('batch_number') + 1;

            $list = BillDiscountList::query()->create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'company_bank_account_id' => (string) $data['company_bank_account_id'],
                'batch_number' => $number,
                'list_number' => $this->listNumber($type, (string) $terms['presentation_date']),
                'list_type' => $type->value,
                'status' => ListStatus::BOZZA->value,
                'presentation_date' => $terms['presentation_date'],
                'value_date' => $plan['value_date'],
                'currency' => $plan['currency'],
                'effects_count' => count($plan['rows']),
                'total_nominal_amount' => $plan['totals']['nominal'],
                'advance_percentage' => $terms['advance_percentage'],
                'discount_rate_percentage' => $terms['discount_rate_percentage'],
                'value_days' => $terms['value_days'],
                'average_bank_days' => $plan['totals']['average_bank_days'],
                'commission_percentage' => $terms['commission_percentage'],
                'commission_fixed_per_effect' => $terms['commission_fixed_per_effect'],
                'discount_interest_amount' => $plan['totals']['interest'],
                'collection_commission_amount' => $plan['totals']['commission'],
                'bank_exposure_amount' => $plan['totals']['exposure'],
                'net_proceeds_amount' => $plan['totals']['net'],
                'notes' => $data['notes'] ?? null,
                'created_by' => $userId,
            ]);

            foreach ($plan['rows'] as $row) {
                BillDiscountListItem::query()->create([
                    'tenant_id' => $tenantId,
                    'company_id' => $tenantId,
                    'bill_discount_list_id' => $list->id,
                    'portfolio_effect_id' => $row['effect_id'],
                    'due_date' => $row['due_date'],
                    'nominal_amount' => $row['nominal_amount'],
                    'exposure_amount' => $row['exposure_amount'],
                    'bank_days' => $row['bank_days'],
                    'interest_amount' => $row['interest_amount'],
                    'commission_amount' => $row['commission_amount'],
                    'net_amount' => $row['net_amount'],
                    'status' => BillDiscountListItem::OPEN,
                    'created_by' => $userId,
                ]);
            }

            PortfolioEffect::query()->whereIn('id', array_column($plan['rows'], 'effect_id'))->update(['current_list_id' => $list->id]);

            return $this->find((string) $list->id);
        });
    }

    /**
     * Presentation to the bank: the effects take the status of the list type, the castelletto is drawn and the Prima Nota is posted.
     */
    public function present(string $id, ?string $userId): BillDiscountList
    {
        return DB::transaction(function () use ($id, $userId): BillDiscountList {
            $list = $this->lock($id);

            if ($list->status !== ListStatus::BOZZA) {
                throw PortfolioException::because('list_not_draft');
            }

            $items = $list->items()->get();
            $type = $list->list_type;

            if ($type->usesCastelletto()) {
                $this->castelletto->assertCapacity((string) $list->company_bank_account_id, (string) $list->bank_exposure_amount, (string) $list->id);
            }

            $target = $type->effectStatus();

            foreach ($items as $item) {
                $effect = PortfolioEffect::query()->whereKey($item->portfolio_effect_id)->lockForUpdate()->firstOrFail();

                if ($effect->status !== EffectStatus::IN_PORTAFOGLIO || (string) $effect->current_list_id !== (string) $list->id) {
                    throw PortfolioException::because('effect_not_in_portfolio', ['effect' => (string) $effect->effect_number]);
                }

                EffectStateMachine::assert($effect->status, $target, $effect->effect_type);
            }

            $entry = $this->poster->post($this->planner->presentation($list, $items), $userId);

            foreach ($items as $item) {
                $effect = PortfolioEffect::query()->whereKey($item->portfolio_effect_id)->firstOrFail();
                $effect->forceFill(['status' => $target->value, 'bank_account_id' => $list->company_bank_account_id, 'updated_by' => $userId])->save();
                $this->recorder->record($effect, 'PRESENTED', EffectStatus::IN_PORTAFOGLIO, $target, $userId, [
                    'amount' => (string) $item->nominal_amount,
                    'journal_entry_id' => (string) $entry->id,
                    'list_id' => (string) $list->id,
                    'occurred_at' => $list->presentation_date->toDateString(),
                    'financials' => [
                        'list_number' => $list->list_number, 'list_type' => $type->value, 'bank_days' => $item->bank_days, 'interest' => (string) $item->interest_amount,
                        'commission' => (string) $item->commission_amount, 'net' => (string) $item->net_amount, 'exposure' => (string) $item->exposure_amount,
                    ],
                ]);
            }

            $list->forceFill(['status' => ListStatus::PRESENTATA->value, 'presentation_journal_entry_id' => (string) $entry->id, 'updated_by' => $userId])->save();

            return $this->find($id);
        });
    }

    /**
     * Records the bank credit of a discount or SBF list (the net proceeds booked at the presentation are confirmed by the bank).
     *
     * @param  array{credited_at?: string|null}  $data
     */
    public function credit(string $id, array $data, ?string $userId): BillDiscountList
    {
        return DB::transaction(function () use ($id, $data, $userId): BillDiscountList {
            $list = $this->lock($id);

            if (! $list->list_type->usesCastelletto()) {
                throw PortfolioException::because('credit_not_applicable');
            }

            if ($list->status !== ListStatus::PRESENTATA) {
                throw PortfolioException::because('list_not_presented');
            }

            $date = (string) ($data['credited_at'] ?? now()->toDateString());
            $list->forceFill(['status' => ListStatus::ACCREDITATA->value, 'credited_at' => $date, 'updated_by' => $userId])->save();

            foreach ($list->items()->where('status', BillDiscountListItem::OPEN)->get() as $item) {
                $effect = PortfolioEffect::query()->whereKey($item->portfolio_effect_id)->firstOrFail();
                $this->recorder->record($effect, 'BANK_CREDIT', $effect->status, $effect->status, $userId, [
                    'amount' => (string) $item->net_amount, 'list_id' => (string) $list->id, 'occurred_at' => $date, 'financials' => ['list_number' => $list->list_number],
                ]);
            }

            return $this->find($id);
        });
    }

    /**
     * Maturity: the effects of the list that fall due (or the chosen ones; a cheque deposit settles at its value date) are collected, the transitory
     * accounts close, the castelletto is released and the list closes when nothing is left open.
     *
     * @param  array{settled_at?: string|null, effect_ids?: list<string>|null}  $data
     */
    public function settle(string $id, array $data, ?string $userId): BillDiscountList
    {
        return DB::transaction(function () use ($id, $data, $userId): BillDiscountList {
            $list = $this->lock($id);

            if (! in_array($list->status, [ListStatus::PRESENTATA, ListStatus::ACCREDITATA], true)) {
                throw PortfolioException::because('list_not_presented');
            }

            $date = (string) ($data['settled_at'] ?? now()->toDateString());
            $isDeposit = $list->list_type === PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI;

            if ($isDeposit && $list->value_date !== null && $list->value_date->toDateString() > $date) {
                throw PortfolioException::because('value_date_not_reached', ['value_date' => $list->value_date->toDateString()]);
            }

            $chosen = (array) ($data['effect_ids'] ?? []);
            $items = $list->items()->where('status', BillDiscountListItem::OPEN)
                ->when($chosen !== [], static fn ($query) => $query->whereIn('portfolio_effect_id', $chosen))
                ->when($chosen === [] && ! $isDeposit, static fn ($query) => $query->whereDate('due_date', '<=', $date))
                ->get();

            if ($items->isEmpty()) {
                throw PortfolioException::because('nothing_to_settle');
            }

            $from = $list->list_type->effectStatus();
            $effects = [];

            foreach ($items as $item) {
                $effect = PortfolioEffect::query()->whereKey($item->portfolio_effect_id)->lockForUpdate()->firstOrFail();

                if ($effect->status !== $from) {
                    throw PortfolioException::because('effect_not_with_bank', ['effect' => (string) $effect->effect_number]);
                }

                EffectStateMachine::assert($effect->status, EffectStatus::INCASSATO, $effect->effect_type);
                $effects[(string) $item->id] = $effect;
            }

            $entry = $this->poster->post($this->planner->settlement($list, $items, $date), $userId);

            foreach ($items as $item) {
                $effect = $effects[(string) $item->id];
                $effect->forceFill(['status' => EffectStatus::INCASSATO->value, 'settled_at' => $date, 'updated_by' => $userId])->save();
                $item->forceFill(['status' => BillDiscountListItem::SETTLED, 'released_at' => now()])->save();
                $this->recorder->record($effect, 'COLLECTED', $from, EffectStatus::INCASSATO, $userId, [
                    'amount' => (string) $item->nominal_amount,
                    'journal_entry_id' => (string) $entry->id,
                    'list_id' => (string) $list->id,
                    'occurred_at' => $date,
                    'financials' => ['list_number' => $list->list_number],
                ]);
            }

            if ($isDeposit && $list->credited_at === null) {
                $list->forceFill(['credited_at' => $date])->save();
            }

            $list->forceFill(['settlement_journal_entry_id' => (string) $entry->id, 'updated_by' => $userId])->save();
            $this->closeIfDone($list, $date);

            return $this->find($id);
        });
    }

    /**
     * Cheque deposit in one step: a deposit list is built and presented. The value date is the deposit date plus the bank value days.
     *
     * @param  array<string, mixed>  $data
     */
    public function deposit(array $data, ?string $userId): BillDiscountList
    {
        $list = $this->create(['list_type' => PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI->value] + $data, $userId);

        return $this->present((string) $list->id, $userId);
    }

    /**
     * A draft is deleted and its effects are free again.
     */
    public function destroy(string $id): void
    {
        DB::transaction(function () use ($id): void {
            $list = $this->lock($id);

            if ($list->status !== ListStatus::BOZZA) {
                throw PortfolioException::because('list_not_draft');
            }

            PortfolioEffect::query()->where('current_list_id', $list->id)->update(['current_list_id' => null]);
            $list->items()->delete();
            $list->delete();
        });
    }

    /**
     * The list closes when none of its effects is open any more (all collected or returned).
     */
    public function closeIfDone(BillDiscountList $list, string $date): void
    {
        if (! $list->items()->where('status', BillDiscountListItem::OPEN)->exists()) {
            $list->forceFill(['status' => ListStatus::CHIUSA->value, 'closed_at' => $date])->save();
        }
    }

    private function lock(string $id): BillDiscountList
    {
        return BillDiscountList::query()->whereKey($id)->lockForUpdate()->first() ?? throw PortfolioException::because('list_not_found', [], 404);
    }

    /**
     * The effects, the terms and the figures of a list.
     *
     * @param  array<string, mixed>  $data
     * @return array{type: PortfolioListType, currency: string, value_date: string|null, terms: array<string, mixed>, rows: list<array<string, mixed>>, totals: array<string, mixed>}
     */
    private function plan(array $data, ?string $exceptListId, bool $reserve = false): array
    {
        $type = PortfolioListType::from((string) $data['list_type']);
        $ids = array_values(array_unique(array_map('strval', (array) $data['effect_ids'])));
        $effects = PortfolioEffect::query()->whereIn('id', $ids)->get()->keyBy('id');

        if ($effects->count() !== count($ids)) {
            throw PortfolioException::because('effect_not_found', [], 404);
        }

        $this->castelletto->bank((string) $data['company_bank_account_id']);
        $date = (string) ($data['presentation_date'] ?? now()->toDateString());
        $valueDays = (int) ($data['value_days'] ?? 0);
        $terms = [
            'presentation_date' => $date,
            'discount_rate_percentage' => Money::norm($data['discount_rate_percentage'] ?? 0),
            'advance_percentage' => $type === PortfolioListType::DISTINTA_SBF ? Money::norm($data['advance_percentage'] ?? 80) : '100.00',
            'value_days' => $valueDays,
            'commission_percentage' => Money::norm($data['commission_percentage'] ?? 0),
            'commission_fixed_per_effect' => Money::norm($data['commission_fixed_per_effect'] ?? 0),
        ];

        $currencies = $effects->pluck('currency')->unique();

        if ($currencies->count() > 1) {
            throw PortfolioException::because('mixed_currency');
        }

        $currency = (string) ($currencies->first() ?? 'EUR');
        $rows = [];
        $totals = ['nominal' => '0.00', 'exposure' => '0.00', 'interest' => '0.00', 'commission' => '0.00', 'net' => '0.00'];
        $weighted = '0';

        foreach ($ids as $effectId) {
            /** @var PortfolioEffect $effect */
            $effect = $effects->get($effectId);
            $this->assertEligible($effect, $type, $date, $reserve);

            $quote = BillDiscountCalculator::quote(
                $type,
                (string) $effect->amount,
                $effect->due_date->toDateString(),
                $date,
                $terms['discount_rate_percentage'],
                $terms['advance_percentage'],
                $valueDays,
                $terms['commission_percentage'],
                $terms['commission_fixed_per_effect'],
                $currency,
            );

            $rows[] = [
                'effect_id' => (string) $effect->id,
                'protocol_number' => (string) $effect->protocol_number,
                'effect_number' => (string) $effect->effect_number,
                'effect_type' => $effect->effect_type->value,
                'customer_id' => $effect->customer_id,
                'drawee_name' => $effect->drawee_name,
                'due_date' => $effect->due_date->toDateString(),
                'nominal_amount' => (string) $effect->amount,
                'exposure_amount' => $quote['exposure'],
                'bank_days' => $quote['bank_days'],
                'interest_amount' => $quote['interest'],
                'commission_amount' => $quote['commission'],
                'net_amount' => $quote['net'],
            ];

            $totals['nominal'] = Money::add($totals['nominal'], (string) $effect->amount);
            $totals['exposure'] = Money::add($totals['exposure'], $quote['exposure']);
            $totals['interest'] = Money::add($totals['interest'], $quote['interest']);
            $totals['commission'] = Money::add($totals['commission'], $quote['commission']);
            $totals['net'] = Money::add($totals['net'], $quote['net']);
            $weighted = bcadd($weighted, bcmul((string) $quote['bank_days'], (string) $effect->amount, 2), 2);
        }

        $totals['average_bank_days'] = Money::isPositive($totals['nominal']) ? Money::halfUp(bcdiv($weighted, $totals['nominal'], 8)) : '0.00';

        return [
            'type' => $type,
            'currency' => $currency,
            'value_date' => $type === PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI ? BillDiscountCalculator::valueDate($date, $valueDays) : null,
            'terms' => $terms,
            'rows' => $rows,
            'totals' => $totals,
        ];
    }

    private function assertEligible(PortfolioEffect $effect, PortfolioListType $type, string $date, bool $reserve): void
    {
        $label = ['effect' => (string) $effect->effect_number];

        if ($effect->direction !== EffectDirection::ATTIVO || $effect->status !== EffectStatus::IN_PORTAFOGLIO) {
            throw PortfolioException::because('effect_not_in_portfolio', $label);
        }

        if (! $type->accepts($effect->effect_type)) {
            throw PortfolioException::because('effect_type_not_accepted', $label + ['type' => $effect->effect_type->value, 'list_type' => $type->value]);
        }

        if ($reserve && $effect->current_list_id !== null) {
            throw PortfolioException::because('effect_in_other_list', $label);
        }

        if ($type !== PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI && $effect->due_date->toDateString() < $date) {
            throw PortfolioException::because('effect_already_matured', $label);
        }
    }

    private function listNumber(PortfolioListType $type, string $date): string
    {
        $prefix = match ($type) {
            PortfolioListType::DISTINTA_SCONTO => 'DS',
            PortfolioListType::DISTINTA_SBF => 'SB',
            PortfolioListType::DISTINTA_DOPO_INCASSO => 'DI',
            PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI => 'VA',
        };
        $year = substr($date, 0, 4);
        $count = BillDiscountList::query()->withTrashed()->where('list_number', 'like', "{$prefix}-{$year}-%")->count();

        return sprintf('%s-%s-%04d', $prefix, $year, $count + 1);
    }

    /**
     * The rows of the printed list (distinta) and of its export.
     *
     * @return Collection<int, BillDiscountListItem>
     */
    public function rows(BillDiscountList $list): Collection
    {
        return $list->items()->with('effect.customer')->get();
    }
}
