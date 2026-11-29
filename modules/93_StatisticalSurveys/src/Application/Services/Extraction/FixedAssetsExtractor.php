<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Fixed asset register movements of the window (criteria `movement`): ACQUISITION (capitalized cost), DISPOSAL (carrying amount at disposal),
 * REVALUATION (net adjustment of the valuations), DEPRECIATION (depreciation schedule lines), OPENING_NET and CLOSING_NET (book value at the last
 * depreciation period before the window / inside it). `asset_type` limits the result to tangible or intangible categories.
 */
final class FixedAssetsExtractor extends AbstractExtractor
{
    public function domain(): SourceDomain
    {
        return SourceDomain::FIXED_ASSETS;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return LineageKind::ASSETS;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return [$this->col('asset_number'), $this->col('asset_name'), $this->col('category'), $this->col('asset_type'), $this->col('event_date', 'date'), $this->col('amount', 'money')];
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if (! $this->hasTables(['eam_fixed_assets', 'eam_asset_categories', 'eam_asset_disposals', 'eam_depreciation_schedules', 'eam_asset_valuations'])) {
            return null;
        }

        $query = match ((string) $spec->criterion('movement')) {
            'ACQUISITION' => $this->acquisitions($spec),
            'DISPOSAL' => $this->disposals($spec),
            'REVALUATION' => $this->revaluations($spec),
            'DEPRECIATION' => $this->depreciation($spec),
            'OPENING_NET' => $this->bookValue($spec, $spec->from->modify('-1 month')->format('Y-m'), true),
            'CLOSING_NET' => $this->bookValue($spec, $spec->to->format('Y-m'), false),
            default => null,
        };

        $type = (string) $spec->criterion('asset_type', 'any');

        if ($query !== null && $type !== 'any') {
            $query->where('c.asset_type', $type);
        }

        return $query;
    }

    private function base(ExtractionSpec $spec, string $amount, string $date): Builder
    {
        return $this->table('eam_fixed_assets', 'f', $spec)
            ->join('eam_asset_categories as c', 'c.id', '=', 'f.category_id')
            ->selectRaw("f.id as id, f.id as subject_key, f.asset_number as asset_number, f.name as asset_name, c.name as category, c.asset_type as asset_type, {$date} as event_date, {$amount} as amount");
    }

    private function acquisitions(ExtractionSpec $spec): Builder
    {
        $date = 'COALESCE(f.capitalization_date, f.acquisition_date)';

        return $this->base($spec, 'COALESCE(NULLIF(f.capitalized_cost, 0), f.acquisition_cost, 0)', $date)
            ->whereRaw("{$date} BETWEEN ? AND ?", [$spec->fromDate(), $spec->toDate()]);
    }

    private function disposals(ExtractionSpec $spec): Builder
    {
        return $this->table('eam_asset_disposals', 'd', $spec)
            ->join('eam_fixed_assets as f', 'f.id', '=', 'd.asset_id')
            ->join('eam_asset_categories as c', 'c.id', '=', 'f.category_id')
            ->whereNotIn('d.status', ['cancelled', 'rejected'])
            ->whereBetween('d.disposal_date', [$spec->fromDate(), $spec->toDate()])
            ->selectRaw('d.id as id, f.id as subject_key, f.asset_number as asset_number, f.name as asset_name, c.name as category, c.asset_type as asset_type, d.disposal_date as event_date, COALESCE(d.carrying_amount_at_disposal, 0) as amount');
    }

    private function revaluations(ExtractionSpec $spec): Builder
    {
        return $this->table('eam_asset_valuations', 'v', $spec)
            ->join('eam_fixed_assets as f', 'f.id', '=', 'v.asset_id')
            ->join('eam_asset_categories as c', 'c.id', '=', 'f.category_id')
            ->whereNotIn('v.status', ['cancelled', 'rejected', 'pending'])
            ->whereBetween('v.valuation_date', [$spec->fromDate(), $spec->toDate()])
            ->selectRaw('v.id as id, f.id as subject_key, f.asset_number as asset_number, f.name as asset_name, c.name as category, c.asset_type as asset_type, v.valuation_date as event_date, COALESCE(v.adjustment_amount, 0) as amount');
    }

    private function depreciation(ExtractionSpec $spec): Builder
    {
        return $this->table('eam_depreciation_schedules', 's', $spec)
            ->join('eam_fixed_assets as f', 'f.id', '=', 's.asset_id')
            ->join('eam_asset_categories as c', 'c.id', '=', 'f.category_id')
            ->where('s.ledger_type', 'statutory')
            ->whereNotIn('s.status', ['cancelled', 'reversed'])
            ->whereBetween('s.period_code', [$spec->from->format('Y-m'), $spec->to->format('Y-m')])
            ->selectRaw('s.id as id, f.id as subject_key, f.asset_number as asset_number, f.name as asset_name, c.name as category, c.asset_type as asset_type, s.period_code as event_date, COALESCE(s.depreciation_amount, 0) as amount');
    }

    /**
     * Book value of every asset at its last depreciation period up to $period; assets disposed up to the date are left out.
     */
    private function bookValue(ExtractionSpec $spec, string $period, bool $beforeWindow): Builder
    {
        $last = DB::table('eam_depreciation_schedules')
            ->selectRaw('asset_id, MAX(period_code) as last_period')
            ->where('tenant_id', $spec->tenantId)
            ->where('ledger_type', 'statutory')
            ->whereNotIn('status', ['cancelled', 'reversed'])
            ->where('period_code', '<=', $period)
            ->whereNull('deleted_at')
            ->groupBy('asset_id');
        $cutoff = $beforeWindow ? $spec->from->modify('-1 day')->format('Y-m-d') : $spec->toDate();

        return $this->table('eam_depreciation_schedules', 's', $spec)
            ->joinSub($last, 'lp', fn ($join) => $join->on('lp.asset_id', '=', 's.asset_id')->on('lp.last_period', '=', 's.period_code'))
            ->join('eam_fixed_assets as f', 'f.id', '=', 's.asset_id')
            ->join('eam_asset_categories as c', 'c.id', '=', 'f.category_id')
            ->where('s.ledger_type', 'statutory')
            ->whereNotIn('s.status', ['cancelled', 'reversed'])
            ->where(fn (Builder $q) => $q->whereNull('f.disposal_date')->orWhere('f.disposal_date', '>', $cutoff))
            ->selectRaw('s.id as id, f.id as subject_key, f.asset_number as asset_number, f.name as asset_name, c.name as category, c.asset_type as asset_type, s.period_code as event_date, COALESCE(s.closing_book_value, 0) as amount');
    }
}
