<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\IntellectualProperty\Application\Services\AgreementService;
use Modules\IntellectualProperty\Application\Services\PatentBoxService;
use Modules\IntellectualProperty\Application\Services\PortfolioService;
use Modules\IntellectualProperty\Models\IpFamily;

/**
 * Demo intellectual property portfolio for the first company of the installation: a Swiss priority patent family extended to the EPO and Italy, a word
 * and figurative trademark with IPI, EUIPO and Madrid filings (Nice classes 9, 35 and 42), an industrial design, an outgoing license with a tiered
 * royalty, advance, minimum guarantee and the CDI CH-IT 5% withholding, an incoming license under the EU Interest and Royalties Directive, and the
 * Patent Box ledgers of the patent family (CH and IT). Idempotent by family code; does nothing without a company or a user. Names and numbers are demo
 * content; every interface text comes from the translation seeders (IntellectualPropertyFrontendTranslations).
 */
final class IntellectualPropertyDemoSeeder extends Seeder
{
    public function run(): void
    {
        $tenant = Tenant::query()->orderBy('created_at')->first();
        $user = $tenant?->users()->first();

        if ($tenant === null || $user === null) {
            return;
        }

        app(TenantContext::class)->runWithTenant($tenant, function () use ($user): void {
            if (IpFamily::query()->where('code', 'IPF-DEMO-001')->exists()) {
                return;
            }

            $userId = (string) $user->id;
            $skus = Product::query()->orderBy('sku')->limit(2)->pluck('sku')->map(static fn (mixed $sku): string => (string) $sku)->all();
            $portfolio = app(PortfolioService::class);

            $patent = $this->patentFamily($portfolio, $skus, $userId);
            $this->trademarkFamily($portfolio, $userId);
            $this->designFamily($portfolio, $userId);
            $this->agreements($patent, $skus, $userId);
            $this->patentBox($patent, $userId);
        });
    }

    /**
     * @param  list<string>  $skus
     */
    private function patentFamily(PortfolioService $portfolio, array $skus, string $userId): IpFamily
    {
        $family = $portfolio->createFamily([
            'code' => 'IPF-DEMO-001', 'title' => 'Adaptive thermal valve', 'abstract' => 'Self-regulating valve for heat pumps with a shape memory actuator.',
            'ip_type' => 'PATENT', 'status' => 'GRANTED_REGISTERED', 'earliest_priority_date' => '2022-03-15', 'priority_country_code' => 'CH',
            'priority_application_number' => 'CH000123/2022',
        ], $userId);

        $portfolio->createFiling((string) $family->id, [
            'jurisdiction_office' => 'IPI_CH', 'country_code' => 'CH', 'application_number' => 'CH000123/2022', 'filing_date' => '2022-03-15',
            'publication_number' => 'CH719001', 'publication_date' => '2023-09-15', 'registration_grant_number' => 'CH719001B1', 'registration_grant_date' => '2024-04-30',
            'status' => 'GRANTED_REGISTERED',
        ], $userId);
        $portfolio->createFiling((string) $family->id, [
            'jurisdiction_office' => 'EPO', 'country_code' => 'EP', 'application_number' => 'EP23160001.4', 'filing_date' => '2023-03-10',
            'publication_number' => 'EP4242001', 'publication_date' => '2024-09-11', 'registration_grant_number' => 'EP4242001B1', 'registration_grant_date' => '2025-05-21',
            'status' => 'GRANTED_REGISTERED',
        ], $userId);
        $portfolio->createFiling((string) $family->id, [
            'jurisdiction_office' => 'UIBM_IT', 'country_code' => 'IT', 'application_number' => '102023000004567', 'filing_date' => '2023-03-14', 'status' => 'PUBLISHED',
        ], $userId);

        return $skus === [] ? $family : $portfolio->linkProducts((string) $family->id, $skus);
    }

    private function trademarkFamily(PortfolioService $portfolio, string $userId): void
    {
        $family = $portfolio->createFamily([
            'code' => 'IPF-DEMO-002', 'title' => 'FATTURAFACILE word and figurative mark', 'ip_type' => 'TRADEMARK', 'status' => 'GRANTED_REGISTERED',
            'earliest_priority_date' => '2021-06-01', 'priority_country_code' => 'CH',
        ], $userId);

        foreach ([
            ['IPI_CH', 'CH', 'CH-P-123456', '2021-06-01', 'WORD', 'GRANTED_REGISTERED', true],
            ['EUIPO', 'EM', '018600001', '2021-11-20', 'COMBINED', 'GRANTED_REGISTERED', false],
            ['WIPO_MADRID', 'WO', '1650001', '2022-01-12', 'COMBINED', 'FILED', true],
        ] as [$office, $country, $number, $date, $mark, $status, $watch]) {
            $portfolio->createFiling((string) $family->id, [
                'jurisdiction_office' => $office, 'country_code' => $country, 'application_number' => $number, 'filing_date' => $date,
                'nice_class_numbers' => [9, 35, 42], 'trademark_mark_type' => $mark, 'status' => $status, 'watch_service_active' => $watch,
            ], $userId);
        }
    }

    private function designFamily(PortfolioService $portfolio, string $userId): void
    {
        $family = $portfolio->createFamily([
            'code' => 'IPF-DEMO-003', 'title' => 'Valve housing design', 'ip_type' => 'INDUSTRIAL_DESIGN', 'status' => 'GRANTED_REGISTERED', 'earliest_priority_date' => '2023-01-20',
        ], $userId);
        $portfolio->createFiling((string) $family->id, [
            'jurisdiction_office' => 'EUIPO', 'country_code' => 'EM', 'application_number' => '009000001-0001', 'filing_date' => '2023-07-10', 'nice_class_numbers' => [23], 'status' => 'GRANTED_REGISTERED',
        ], $userId);
    }

    /**
     * @param  list<string>  $skus
     */
    private function agreements(IpFamily $patent, array $skus, string $userId): void
    {
        $counterparty = Contact::query()->orderBy('created_at')->first();

        if ($counterparty === null) {
            return;
        }

        $agreements = app(AgreementService::class);
        $out = $agreements->create([
            'contract_code' => 'LIC-DEMO-OUT', 'title' => 'Thermal valve license for the DACH market', 'direction' => 'LICENSING_OUT', 'counterparty_id' => (string) $counterparty->id,
            'ip_family_ids' => [(string) $patent->id], 'covered_product_skus' => $skus, 'territory_codes' => ['CH', 'DE', 'AT'], 'exclusivity' => 'EXCLUSIVE',
            'effective_date' => '2025-01-01', 'expiration_date' => '2030-12-31', 'royalty_basis' => 'TIERED_VOLUME_REVENUE', 'tier_mode' => 'PROGRESSIVE',
            'royalty_rate_tiers' => [
                ['min' => 0, 'max' => 100000, 'rate_percent' => 5.0, 'fixed_unit_amount' => null],
                ['min' => 100000, 'max' => 500000, 'rate_percent' => 4.0, 'fixed_unit_amount' => null],
                ['min' => 500000, 'max' => null, 'rate_percent' => 3.0, 'fixed_unit_amount' => null],
            ],
            'deductible_items_config' => ['returns' => true, 'unconditional_discounts' => true, 'freight' => true], 'billing_frequency' => 'QUARTERLY',
            'minimum_guarantee_amount' => 10000, 'minimum_guarantee_period' => 'ANNUAL', 'upfront_advance_amount' => 20000,
            'withholding_tax_regime' => 'CDI_CH_IT_5_PERCENT', 'withholding_tax_rate' => 5, 'currency' => 'EUR',
        ], $userId);
        $agreements->changeStatus((string) $out->id, 'ACTIVE');

        $in = $agreements->create([
            'contract_code' => 'LIC-DEMO-IN', 'title' => 'Sensor firmware license from a German university spin-off', 'direction' => 'LICENSING_IN', 'counterparty_id' => (string) $counterparty->id,
            'ip_family_ids' => [], 'covered_product_skus' => $skus, 'territory_codes' => [], 'exclusivity' => 'NON_EXCLUSIVE', 'effective_date' => '2025-01-01',
            'royalty_basis' => 'FIXED_PER_UNIT', 'tier_mode' => 'PROGRESSIVE', 'royalty_rate_tiers' => [['min' => 0, 'max' => null, 'rate_percent' => null, 'fixed_unit_amount' => 1.25]],
            'deductible_items_config' => ['returns' => true], 'billing_frequency' => 'QUARTERLY', 'minimum_guarantee_amount' => 0, 'upfront_advance_amount' => 0,
            'withholding_tax_regime' => 'EU_INTEREST_ROYALTIES_DIRECTIVE', 'withholding_tax_rate' => 0, 'currency' => 'EUR',
        ], $userId);
        $agreements->changeStatus((string) $in->id, 'ACTIVE');
    }

    private function patentBox(IpFamily $patent, string $userId): void
    {
        $patentBox = app(PatentBoxService::class);
        $patentBox->save((string) $patent->id, 2025, 'CH_LAID_ART_24A_CANTONAL', [
            'qualifying_rd_internal_costs' => 180000, 'qualifying_rd_unrelated_outsourced_costs' => 40000, 'non_qualifying_related_party_rd_costs' => 20000,
            'ip_acquisition_costs' => 0, 'eligible_ip_gross_income' => 300000, 'eligible_ip_net_profit' => 120000, 'ch_cantonal_relief_percentage' => 90, 'currency' => 'CHF',
        ], $userId);
        $patentBox->save((string) $patent->id, 2025, 'IT_DL_146_2021_SUPER_DEDUCTION_110', [
            'qualifying_rd_internal_costs' => 180000, 'qualifying_rd_unrelated_outsourced_costs' => 40000, 'non_qualifying_related_party_rd_costs' => 20000,
            'ip_acquisition_costs' => 0, 'currency' => 'EUR',
        ], $userId);
    }
}
