<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Net invoiced turnover (SALES_INVOICES, credit notes reduce it, converted with the exchange rate of the invoice) or net order intake (SALES_ORDERS)
 * of the window, split by the country of the customer: DOMESTIC (the country of the company), EUROZONE (another euro area country) and EXTRA_EU
 * (everything else), criteria `market`. Criteria `channel` = ECOMMERCE keeps the web shop orders only.
 */
final class SalesExtractor extends AbstractExtractor
{
    public function __construct(private readonly SourceDomain $source = SourceDomain::SALES_INVOICES) {}

    public function domain(): SourceDomain
    {
        return $this->source;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return $this->source === SourceDomain::SALES_INVOICES ? LineageKind::INVOICES : LineageKind::ORDERS;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return [
            $this->col($this->source === SourceDomain::SALES_INVOICES ? 'invoice_number' : 'order_number'), $this->col('event_date', 'date'), $this->col('customer'),
            $this->col('country'), $this->col('amount', 'money'),
        ];
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        $invoices = $this->source === SourceDomain::SALES_INVOICES;

        if (! $this->hasTables([$invoices ? 'invoices' : 'sales_orders', 'contacts'])) {
            return null;
        }

        $query = $invoices ? $this->invoices($spec) : $this->orders($spec);
        $this->market($query, $spec);

        return $query;
    }

    private function invoices(ExtractionSpec $spec): Builder
    {
        $credits = (array) config('statistical_surveys.credit_invoice_types');
        $marks = implode(',', array_fill(0, count($credits), '?'));

        return $this->table('invoices', 'd', $spec)
            ->join('contacts as c', 'c.id', '=', 'd.contact_id')
            ->whereNotIn('d.status', ['draft', 'cancelled', 'canceled'])
            ->where('d.invoice_type', '<>', 'proforma')
            ->whereBetween('d.date', [$spec->fromDate(), $spec->toDate()])
            ->selectRaw("d.id as id, d.id as subject_key, d.invoice_number as invoice_number, d.date as event_date, COALESCE(c.company_name, c.last_name) as customer, COALESCE(c.country, ?) as country, COALESCE(d.total_net, 0) * COALESCE(d.exchange_rate, 1) * CASE WHEN LOWER(d.invoice_type) IN ({$marks}) OR UPPER(COALESCE(d.document_type, '')) IN ('TD04', 'TD08') THEN -1 ELSE 1 END as amount", [$spec->homeCountry, ...$credits]);
    }

    private function orders(ExtractionSpec $spec): Builder
    {
        $query = $this->table('sales_orders', 'd', $spec)
            ->join('contacts as c', 'c.id', '=', 'd.contact_id')
            ->whereNotIn('d.status', (array) config('statistical_surveys.excluded_order_statuses'))
            ->whereBetween('d.date', [$spec->fromDate(), $spec->toDate()])
            ->selectRaw('d.id as id, d.id as subject_key, d.order_number as order_number, d.date as event_date, COALESCE(c.company_name, c.last_name) as customer, COALESCE(c.country, ?) as country, COALESCE(d.total_net, 0) as amount', [$spec->homeCountry]);

        if ($spec->criterion('channel') === 'ECOMMERCE') {
            $types = (array) config('statistical_surveys.ecommerce_order_types');
            $query->whereRaw('LOWER(COALESCE(d.order_type, \'\')) IN ('.implode(',', array_fill(0, count($types), '?')).')', $types);
        }

        return $query;
    }

    private function market(Builder $query, ExtractionSpec $spec): void
    {
        $market = $spec->criterion('market');

        if (! is_string($market)) {
            return;
        }

        $home = strtoupper($spec->homeCountry);
        $euro = array_values(array_diff((array) config('statistical_surveys.euro_area'), [$home]));
        $marks = implode(',', array_fill(0, max(1, count($euro)), '?'));
        $country = 'UPPER(COALESCE(c.country, ?))';

        match ($market) {
            'DOMESTIC' => $query->whereRaw("{$country} = ?", [$home, $home]),
            'EUROZONE' => $query->whereRaw("{$country} <> ? AND {$country} IN ({$marks})", [$home, $home, $home, ...($euro === [] ? [''] : $euro)]),
            default => $query->whereRaw("{$country} <> ? AND {$country} NOT IN ({$marks})", [$home, $home, $home, ...($euro === [] ? [''] : $euro)]),
        };
    }
}
