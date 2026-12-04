<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Associations\Enums\FundDirection;
use Modules\Associations\Enums\FundType;
use Modules\Associations\Exceptions\AssociationException;
use Modules\Associations\Models\Donation;
use Modules\Associations\Models\FundMovement;
use Modules\Associations\Models\FundProject;
use Modules\Associations\Support\Money;

/**
 * The funds of the association: what came in earmarked for each restricted fund (donations and allocations), what was released from it, and what is left. Money
 * without an earmark belongs to the unrestricted fund. A restricted fund can never be released below zero.
 */
final class FundAccountingService
{
    public const string Unrestricted = 'unrestricted';

    /**
     * @param  array<string, mixed>  $data
     */
    public function createFund(array $data): FundProject
    {
        return FundProject::create([...$data, 'target_amount' => isset($data['target_amount']) ? Money::normalize((string) $data['target_amount']) : null]);
    }

    /**
     * @param  array{direction: string, amount: string, moved_on: string, description: string, source_type?: ?string, source_id?: ?string}  $data
     */
    public function recordMovement(FundProject $fund, array $data): FundMovement
    {
        return DB::transaction(function () use ($fund, $data): FundMovement {
            FundProject::query()->whereKey($fund->id)->lockForUpdate()->first();
            $direction = FundDirection::from($data['direction']);
            $amount = Money::normalize($data['amount']);

            if (! Money::isPositive($amount)) {
                throw new AssociationException(__('association_nonprofit.movement_amount_invalid'));
            }

            if ($direction === FundDirection::Outflow && Money::compare($this->balanceOf($fund), $amount) < 0) {
                throw new AssociationException(__('association_nonprofit.fund_insufficient', ['fund' => $fund->name]));
            }

            return FundMovement::create([...$data, 'fund_project_id' => $fund->id, 'direction' => $direction, 'amount' => $amount]);
        });
    }

    /**
     * Income, releases and balance of every fund up to the end of a year (all time when no year is given), the unrestricted fund first.
     *
     * @return array{funds: list<array<string, mixed>>, totals: array{restricted: string, unrestricted: string, total: string}}
     */
    public function balances(?int $year = null): array
    {
        $until = $year === null ? null : CarbonImmutable::create($year, 12, 31)->toDateString();
        $donations = Donation::query()
            ->where('kind', Donation::Money)->where('status', 'recorded')
            ->when($until !== null, static fn ($query) => $query->whereDate('received_on', '<=', $until))
            ->get(['fund_project_id', 'amount'])->groupBy(static fn (Donation $donation): string => $donation->fund_project_id ?? self::Unrestricted);
        $movements = FundMovement::query()
            ->when($until !== null, static fn ($query) => $query->whereDate('moved_on', '<=', $until))
            ->get(['fund_project_id', 'direction', 'amount'])->groupBy('fund_project_id');

        $sum = static fn (iterable $rows): string => collect($rows)->reduce(static fn (string $total, $row): string => Money::add($total, Money::normalize((string) $row->amount)), '0.00');
        $rows = [];
        $restricted = '0.00';

        foreach (FundProject::query()->orderBy('code')->get() as $fund) {
            $income = Money::add($sum($donations->get($fund->id, [])), $sum(collect($movements->get($fund->id, []))->where('direction', FundDirection::Inflow)));
            $released = $sum(collect($movements->get($fund->id, []))->where('direction', FundDirection::Outflow));
            $balance = Money::sub($income, $released);
            $restricted = Money::add($restricted, $balance);
            $rows[] = [
                'id' => $fund->id,
                'code' => $fund->code,
                'name' => $fund->name,
                'fund_type' => $fund->fund_type->value,
                'is_active' => $fund->is_active,
                'target_amount' => $fund->target_amount,
                'income' => $income,
                'released' => $released,
                'balance' => $balance,
                'progress_percent' => $fund->target_amount !== null && Money::isPositive((string) $fund->target_amount)
                    ? (float) bcmul(bcdiv($balance, (string) $fund->target_amount, 4), '100', 2)
                    : null,
            ];
        }

        $free = $sum($donations->get(self::Unrestricted, []));
        array_unshift($rows, [
            'id' => null, 'code' => 'FREE', 'name' => null, 'fund_type' => FundType::Unrestricted->value, 'is_active' => true, 'target_amount' => null,
            'income' => $free, 'released' => '0.00', 'balance' => $free, 'progress_percent' => null,
        ]);

        return ['funds' => $rows, 'totals' => ['restricted' => $restricted, 'unrestricted' => $free, 'total' => Money::add($restricted, $free)]];
    }

    public function balanceOf(FundProject $fund): string
    {
        $income = Donation::query()->where('fund_project_id', $fund->id)->where('kind', Donation::Money)->where('status', 'recorded')->sum('amount');
        $inflow = FundMovement::query()->where('fund_project_id', $fund->id)->where('direction', FundDirection::Inflow->value)->sum('amount');
        $outflow = FundMovement::query()->where('fund_project_id', $fund->id)->where('direction', FundDirection::Outflow->value)->sum('amount');

        return Money::sub(Money::add(Money::normalize((string) $income), Money::normalize((string) $inflow)), Money::normalize((string) $outflow));
    }
}
