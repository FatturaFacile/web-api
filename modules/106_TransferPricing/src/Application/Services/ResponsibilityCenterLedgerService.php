<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\Controlling\Models\AnalyticalLedgerEntry;
use Modules\TransferPricing\Domain\Services\CenterPerformance;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Models\InternalTransfer;
use Modules\TransferPricing\Models\ResponsibilityCenter;

/**
 * P&L and capital performance per responsibility center, from the analytical ledger of the linked cost center and the internal transfers:
 * external revenue, internal transfers in / out, direct and indirect costs, contribution margin, EBIT, ROCE and ROI. A parent rolls up its children; the
 * transfers between the centers of one roll-up cancel out (they are internal to the node).
 */
final class ResponsibilityCenterLedgerService
{
    private const array DIRECT_NATURES = ['direct_material', 'direct_labor', 'variable_overhead'];

    public function __construct(private readonly ResponsibilityCenterService $centers) {}

    /**
     * Period of a request: the current calendar year up to today when no dates are given.
     *
     * @return array{0: CarbonImmutable, 1: CarbonImmutable}
     */
    public function period(?string $from, ?string $to): array
    {
        $end = $to !== null && $to !== '' ? CarbonImmutable::parse($to) : CarbonImmutable::today();
        $start = $from !== null && $from !== '' ? CarbonImmutable::parse($from) : $end->startOfYear();

        return [$start->startOfDay(), $end->endOfDay()];
    }

    /**
     * @return array{center: array<string, mixed>, period: array{from: string, to: string}, scorecard: array<string, mixed>, children: list<array<string, mixed>>}
     */
    public function pnl(string $centerId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $center = $this->centers->find($centerId);
        $data = $this->load($from, $to);
        $children = ResponsibilityCenter::query()->where('parent_id', $centerId)->orderBy('code')->get();

        return [
            'center' => ['id' => $center->getKey(), 'code' => $center->code, 'name' => $center->name, 'center_type' => $center->center_type->value, 'currency' => $center->currency],
            'period' => ['from' => $from->toDateString(), 'to' => $to->toDateString()],
            'scorecard' => $this->scorecard($data, (string) $center->getKey()),
            'children' => $children->map(fn (ResponsibilityCenter $child): array => [
                'center' => ['id' => $child->getKey(), 'code' => $child->code, 'name' => $child->name, 'center_type' => $child->center_type->value],
                'scorecard' => $this->scorecard($data, (string) $child->getKey()),
            ])->all(),
        ];
    }

    /**
     * Scorecard of every active center (rolled up).
     *
     * @return list<array{center: array<string, mixed>, scorecard: array<string, mixed>}>
     */
    public function overview(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $data = $this->load($from, $to);

        return $data['centers']->where('is_active', true)->map(fn (ResponsibilityCenter $center): array => [
            'center' => [
                'id' => $center->getKey(), 'code' => $center->code, 'name' => $center->name, 'center_type' => $center->center_type->value,
                'currency' => $center->currency, 'parent_id' => $center->parent_id,
            ],
            'scorecard' => $this->scorecard($data, (string) $center->getKey()),
        ])->values()->all();
    }

    /**
     * @return array{centers: Collection<int, ResponsibilityCenter>, own: array<string, array{revenue: int, direct: int, indirect: int}>, transfers: list<array{from: string, to: string, amount: int}>, children: array<string, list<string>>}
     */
    private function load(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $centers = ResponsibilityCenter::query()->orderBy('code')->get();
        $centerByAnalytical = [];

        foreach ($centers as $center) {
            if ($center->analytical_cost_center_id !== null) {
                $centerByAnalytical[(string) $center->analytical_cost_center_id][] = (string) $center->getKey();
            }
        }

        $own = [];

        foreach ($centers as $center) {
            $own[(string) $center->getKey()] = ['revenue' => 0, 'direct' => 0, 'indirect' => 0];
        }

        if ($centerByAnalytical !== []) {
            $rows = AnalyticalLedgerEntry::query()
                ->whereIn('cost_center_id', array_keys($centerByAnalytical))
                ->whereDate('posting_date', '>=', $from->toDateString())
                ->whereDate('posting_date', '<=', $to->toDateString())
                ->selectRaw('cost_center_id, nature_type, SUM(amount) AS total')
                ->groupBy('cost_center_id', 'nature_type')
                ->get();

            foreach ($rows as $row) {
                $cents = Cents::from($row->getAttribute('total'));
                $bucket = $row->nature_type === 'revenue' ? 'revenue' : (in_array($row->nature_type, self::DIRECT_NATURES, true) ? 'direct' : 'indirect');

                foreach ($centerByAnalytical[(string) $row->cost_center_id] as $centerId) {
                    $own[$centerId][$bucket] += $cents;
                }
            }
        }

        $transfers = InternalTransfer::query()
            ->whereDate('transfer_date', '>=', $from->toDateString())
            ->whereDate('transfer_date', '<=', $to->toDateString())
            ->get(['from_center_id', 'to_center_id', 'amount'])
            ->map(static fn (InternalTransfer $transfer): array => ['from' => (string) $transfer->from_center_id, 'to' => (string) $transfer->to_center_id, 'amount' => Cents::from($transfer->amount)])
            ->all();

        $children = [];

        foreach ($centers as $center) {
            $children[(string) ($center->parent_id ?? '')][] = (string) $center->getKey();
        }

        return ['centers' => $centers, 'own' => $own, 'transfers' => $transfers, 'children' => $children];
    }

    /**
     * @param  array{centers: Collection<int, ResponsibilityCenter>, own: array<string, array{revenue: int, direct: int, indirect: int}>, transfers: list<array{from: string, to: string, amount: int}>, children: array<string, list<string>>}  $data
     * @return array<string, mixed>
     */
    private function scorecard(array $data, string $centerId): array
    {
        $members = [];
        $queue = [$centerId];

        while ($queue !== []) {
            $current = array_shift($queue);

            if (isset($members[$current])) {
                continue;
            }

            $members[$current] = true;

            foreach ($data['children'][$current] ?? [] as $child) {
                $queue[] = $child;
            }
        }

        $revenue = $direct = $indirect = $capital = 0;

        foreach (array_keys($members) as $memberId) {
            $figures = $data['own'][$memberId] ?? ['revenue' => 0, 'direct' => 0, 'indirect' => 0];
            $revenue += $figures['revenue'];
            $direct += $figures['direct'];
            $indirect += $figures['indirect'];
            $center = $data['centers']->firstWhere('id', $memberId);
            $capital += $center === null ? 0 : Cents::from($center->invested_capital);
        }

        $in = $out = 0;

        foreach ($data['transfers'] as $transfer) {
            $fromInside = isset($members[$transfer['from']]);
            $toInside = isset($members[$transfer['to']]);

            if ($fromInside && ! $toInside) {
                $in += $transfer['amount'];
            } elseif ($toInside && ! $fromInside) {
                $out += $transfer['amount'];
            }
        }

        return CenterPerformance::scorecard($revenue, $in, $direct, $indirect, $out, $capital);
    }
}
