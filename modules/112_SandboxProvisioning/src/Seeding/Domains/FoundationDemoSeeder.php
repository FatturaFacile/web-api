<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Services\ChartTemplates\ChartTemplateImporter;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoText;

/**
 * Accounting foundation of the demo company: the chart of accounts of the blueprint template (through the real template importer), the fiscal years and
 * periods that cover the history, cost centres, units of measure, payment terms and, for the Swiss company, the EUR/CHF exchange rates of the 12 months.
 */
final class FoundationDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'foundation';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $rows = 0;
        $tenantId = $context->tenantId();

        $import = app(ChartTemplateImporter::class)->import($tenantId, (string) $context->blueprint->chart_of_accounts_template, null, true, $context->language());
        $rows += $import['created'];

        $ledger = DemoLedger::of($context);
        $ledger->loadAccounts();

        $rows += $this->companyAddress($context);
        $rows += $this->fiscalYears($context);
        $ledger->registerPeriods();

        $rows += $this->costCenters($context);
        $rows += $this->unitsOfMeasure($context);
        $rows += $this->paymentTerms($context);
        $rows += $this->vatCodes($context);

        if ($context->isSwiss()) {
            $rows += $this->exchangeRates($context);
        }

        return $rows;
    }

    /**
     * The registered office goes into the tenant settings, where the invoice and e-invoice builders read it. Existing settings are kept.
     */
    private function companyAddress(DemoSeedContext $context): int
    {
        $ch = $context->isSwiss();
        $profile = (array) ($context->blueprint->company_profile ?? []);
        $company = [
            'street' => $ch ? 'Via Industria' : 'Via Gaetano De Castillia',
            'house_number' => $ch ? '14' : '8',
            'postal_code' => $ch ? '6900' : '20124',
            'city' => (string) ($profile['city'] ?? ($ch ? 'Lugano' : 'Milano')),
            'province' => (string) ($profile['canton'] ?? $profile['province'] ?? ($ch ? 'TI' : 'MI')),
            'country' => $context->country(),
        ];
        $current = DB::table('tenants')->where('id', $context->tenantId())->value('settings');
        $settings = is_string($current) ? (json_decode($current, true) ?: []) : [];
        $settings['street'] = $company['street'].' '.$company['house_number'];
        $settings['postal_code'] = $company['postal_code'];
        $settings['city'] = $company['city'];
        $settings['province'] = $company['province'];
        $settings['preferences']['company'] = $company;
        DB::table('tenants')->where('id', $context->tenantId())->update(['settings' => json_encode($settings, JSON_UNESCAPED_UNICODE)]);

        return 1;
    }

    private function fiscalYears(DemoSeedContext $context): int
    {
        $tenantId = $context->tenantId();
        $years = [];
        $periods = [];
        $firstYear = (int) $context->historyStart()->format('Y');
        $lastYear = (int) $context->anchorDate->format('Y');

        for ($year = $firstYear; $year <= $lastYear; $year++) {
            $yearId = $context->id('fiscal-year-'.$year);
            $years[] = [
                'id' => $yearId,
                'tenant_id' => $tenantId,
                'year_code' => (string) $year,
                'start_date' => $year.'-01-01',
                'end_date' => $year.'-12-31',
                'status' => 'open',
                'is_locked' => false,
            ];
            for ($month = 1; $month <= 12; $month++) {
                $start = CarbonImmutable::create($year, $month, 1);
                $periods[] = [
                    'id' => $context->id('fiscal-period-'.$year.'-'.$month),
                    'tenant_id' => $tenantId,
                    'fiscal_year_id' => $yearId,
                    'period_number' => $month,
                    'period_name' => $start->locale($context->language())->isoFormat('MMMM YYYY'),
                    'start_date' => $start->toDateString(),
                    'end_date' => $start->endOfMonth()->toDateString(),
                    'status' => 'open',
                ];
            }
        }

        return DemoDb::insert($context, 'fiscal_years', $years) + DemoDb::insert($context, 'fiscal_periods', $periods);
    }

    private function costCenters(DemoSeedContext $context): int
    {
        $rows = [];
        $list = $context->isSwiss()
            ? [
                ['PROD', DemoText::pick($context, 'Produzione Lugano', 'Produktion Lugano', 'Production Lugano')],
                ['ADM', DemoText::pick($context, 'Amministrazione', 'Verwaltung', 'Administration')],
                ['VEND', DemoText::pick($context, 'Vendite e marketing', 'Verkauf und Marketing', 'Ventes et marketing')],
                ['PSA', DemoText::pick($context, 'Progetti e servizi', 'Projekte und Dienstleistungen', 'Projets et services')],
                ['ZH', DemoText::pick($context, 'Filiale di Zurigo', 'Filiale Zürich', 'Succursale de Zurich')],
            ]
            : [
                ['PROD', 'Produzione Milano'],
                ['ADM', 'Amministrazione'],
                ['VEN', 'Vendite e marketing'],
                ['COMM', 'Commesse e cantieri'],
            ];
        foreach ($list as [$code, $name]) {
            $rows[] = [
                'id' => $context->id('cost-center-'.$code),
                'tenant_id' => $context->tenantId(),
                'code' => $code,
                'name' => $name,
                'is_active' => true,
            ];
            $context->put('cost_center.'.$code, $context->id('cost-center-'.$code));
        }

        return DemoDb::insert($context, 'cost_centers', $rows);
    }

    private function unitsOfMeasure(DemoSeedContext $context): int
    {
        $rows = [];
        foreach ([
            ['PZ', 'Pezzo'], ['KG', 'Chilogrammo'], ['M', 'Metro'], ['H', 'Ora'], ['SET', 'Set'], ['GG', 'Giorno'],
        ] as [$code, $name]) {
            $id = $context->id('uom-'.$code);
            $rows[] = ['id' => $id, 'tenant_id' => $context->tenantId(), 'code' => $code, 'name' => $name];
            $context->put('uom.'.$code, $id);
        }

        return DemoDb::insert($context, 'units_of_measure', $rows);
    }

    private function paymentTerms(DemoSeedContext $context): int
    {
        $rows = [];
        $list = $context->isSwiss()
            ? [['NET30', 'Pagamento a 30 giorni netto', 30, false, null, null], ['NET20', 'Pagamento a 20 giorni netto', 20, false, null, null], ['NET60', 'Pagamento a 60 giorni netto', 60, false, null, null], ['SKONTO', '10 giorni 2 % sconto, 30 giorni netto', 30, false, 2.0, 10]]
            : [['BB30', 'Bonifico bancario 30 giorni data fattura', 30, false, null, null], ['BB30FM', 'Bonifico bancario 30 giorni fine mese', 30, true, null, null], ['BB60', 'Bonifico bancario 60 giorni data fattura', 60, false, null, null], ['RB60FM', 'Ri.Ba. 60 giorni fine mese', 60, true, null, null]];
        foreach ($list as [$code, $name, $days, $eom, $discount, $discountDays]) {
            $id = $context->id('payment-term-'.$code);
            $rows[] = [
                'id' => $id,
                'tenant_id' => $context->tenantId(),
                'code' => $code,
                'name' => $name,
                'days' => $days,
                'end_of_month' => $eom,
                'discount_percent' => $discount,
                'discount_days' => $discountDays,
                'sdi_terms_code' => $context->isItalian() ? 'TP02' : null,
            ];
            $context->put('payment_term.'.$code, ['id' => $id, 'days' => $days, 'eom' => $eom]);
        }

        return DemoDb::insert($context, 'payment_terms', $rows);
    }

    /**
     * Registers the global VAT codes of the country in the bag (they are reference data shared by every tenant).
     */
    private function vatCodes(DemoSeedContext $context): int
    {
        $codes = DB::table('vat_codes')
            ->where(static function ($query) use ($context): void {
                $query->whereNull('tenant_id')->orWhere('tenant_id', $context->tenantId());
            })
            ->where('country_iso', $context->country())
            ->get(['id', 'code', 'rate'])
            ->mapWithKeys(static fn ($c): array => [(string) $c->code => ['id' => (string) $c->id, 'rate' => (float) $c->rate]])
            ->all();
        $context->put('vat_codes', $codes);

        return 0;
    }

    private function exchangeRates(DemoSeedContext $context): int
    {
        $rows = [];
        $start = $context->historyStart();
        $days = (int) $start->diffInDays($context->anchorDate);
        $monthly = [];

        for ($i = 0; $i <= $days; $i++) {
            $date = $start->addDays($i);
            if ($date->isWeekend()) {
                continue;
            }
            $rate = self::eurChf($i);
            $rows[] = [
                'id' => $context->id('fx-eurchf-'.$date->toDateString()),
                'tenant_id' => $context->tenantId(),
                'source' => 'EUR',
                'target' => 'CHF',
                'rate' => $rate,
                'effective_date' => $date->toDateString(),
                'rate_type' => 'mid',
                'rate_source' => 'manual',
                'is_derived' => false,
                'version' => 1,
                'reason' => 'Demo reference rate',
            ];
            $monthly[$date->format('Y-m')][] = $rate;
        }
        foreach ($monthly as $month => $rates) {
            $rows[] = [
                'id' => $context->id('fx-eurchf-avg-'.$month),
                'tenant_id' => $context->tenantId(),
                'source' => 'EUR',
                'target' => 'CHF',
                'rate' => round(array_sum($rates) / count($rates), 6),
                'effective_date' => CarbonImmutable::parse($month.'-01')->endOfMonth()->toDateString(),
                'rate_type' => 'average',
                'rate_source' => 'estv',
                'is_derived' => false,
                'version' => 1,
                'reason' => 'Monthly average rate for the VAT return',
            ];
        }
        $context->put('fx.first_day', $start->toDateString());

        return DemoDb::insert($context, 'exchange_rates', $rows);
    }

    /**
     * A smooth, bounded EUR to CHF curve around 0.94: a slow wave plus a small deterministic daily jitter.
     */
    public static function eurChf(int $dayIndex): float
    {
        $jitter = ((crc32('eurchf'.$dayIndex) % 1000) / 1000 - 0.5) * 0.004;

        return round(0.945 + 0.018 * sin($dayIndex / 37.0) + $jitter, 6);
    }
}
