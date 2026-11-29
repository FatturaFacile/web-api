<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Net retail sales of the completed point of sale receipts of the window, by product category group (criteria `category_group`: FOOD when the name of the
 * product category contains one of the configured food keywords, else NON_FOOD). Line amounts are converted to net with the tax rate of the line.
 */
final class PosRetailExtractor extends AbstractExtractor
{
    public function domain(): SourceDomain
    {
        return SourceDomain::POS_RETAIL;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return LineageKind::POS_SALES;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return [$this->col('receipt_number'), $this->col('event_date', 'date'), $this->col('product'), $this->col('category'), $this->col('quantity', 'number'), $this->col('amount', 'money')];
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if (! $this->hasTables(['pos_sales', 'pos_sale_items', 'products', 'product_categories'])) {
            return null;
        }

        $query = $this->table('pos_sale_items', 'it', $spec)
            ->join('pos_sales as s', 's.id', '=', 'it.pos_sale_id')
            ->leftJoin('products as p', 'p.id', '=', 'it.product_id')
            ->leftJoin('product_categories as pc', 'pc.id', '=', 'p.category_id')
            ->whereNull('s.deleted_at')
            ->where('s.status', 'completed')
            ->where('s.created_at', '>=', $spec->fromDate().' 00:00:00')
            ->where('s.created_at', '<=', $spec->toDate().' 23:59:59')
            ->selectRaw('it.id as id, it.id as subject_key, s.receipt_number as receipt_number, s.created_at as event_date, COALESCE(p.name, it.description) as product, pc.name as category, it.quantity as quantity, COALESCE(it.line_total, 0) / (1 + COALESCE(it.tax_rate, 0) / 100.0) as amount');

        $group = $spec->criterion('category_group');

        if (is_string($group)) {
            $keywords = (array) config('statistical_surveys.food_category_keywords');
            $food = implode(' OR ', array_fill(0, count($keywords), "LOWER(COALESCE(pc.name, '')) LIKE ?"));
            $bindings = array_map(static fn (mixed $keyword): string => '%'.strtolower((string) $keyword).'%', $keywords);
            $query->whereRaw($group === 'FOOD' ? "({$food})" : "NOT ({$food})", $bindings);
        }

        return $query;
    }
}
