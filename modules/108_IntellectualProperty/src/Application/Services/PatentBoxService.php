<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Collection;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\DocumentTrust\Contracts\TrustedTimestampProvider;
use Modules\IntellectualProperty\Domain\Enums\AgreementDirection;
use Modules\IntellectualProperty\Domain\Enums\AwardPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\DossierStatus;
use Modules\IntellectualProperty\Domain\Enums\StatementStatus;
use Modules\IntellectualProperty\Domain\Enums\TaxRegime;
use Modules\IntellectualProperty\Domain\Exceptions\IntellectualPropertyException;
use Modules\IntellectualProperty\Domain\Services\DossierIntegrity;
use Modules\IntellectualProperty\Domain\Services\PatentBoxCalculator;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpInventorAward;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;
use Modules\Projects\Models\ProjectTimesheet;

/**
 * Patent Box of an IP family and a fiscal year: the R&D cost buckets (a internal from the approved project timesheets, b unrelated outsourced, c related
 * party, d acquisition), the OECD nexus ratio, the Swiss cantonal relief (Art. 24a-24b LAID) with the Art. 25a R&D deduction simulation, the Italian
 * D.L. 146/2021 super deduction with the 8-year recapture, and the documentation dossier ("idonea documentazione") with its SHA-256 hash and time stamp.
 */
final class PatentBoxService
{
    private const array MANUAL_COSTS = ['qualifying_rd_unrelated_outsourced_costs', 'non_qualifying_related_party_rd_costs'];

    public function __construct(
        private readonly PortfolioService $portfolio,
        private readonly PatentBoxCalculator $calculator,
        private readonly DossierIntegrity $integrity,
        private readonly TrustedTimestampProvider $timestamps,
    ) {}

    /**
     * Calculation without saving.
     *
     * @param  array<string, mixed>  $overrides  qualifying_rd_internal_costs, qualifying_rd_unrelated_outsourced_costs, non_qualifying_related_party_rd_costs, ip_acquisition_costs, eligible_ip_gross_income, eligible_ip_net_profit, ch_cantonal_relief_percentage
     * @return array<string, mixed>
     *
     * @throws IntellectualPropertyException family_not_found
     */
    public function compute(string $familyId, int $fiscalYear, string $regime, array $overrides = []): array
    {
        $family = $this->portfolio->family($familyId);
        $taxRegime = TaxRegime::from($regime);
        $existing = $this->ledgerOf($familyId, $fiscalYear, $taxRegime);
        $currency = (string) ($overrides['currency'] ?? ($taxRegime === TaxRegime::CH_LAID_ART_24A_CANTONAL ? 'CHF' : 'EUR'));

        $auto = [
            'qualifying_rd_internal_costs' => $this->internalCosts($family, $fiscalYear),
            'ip_acquisition_costs' => $this->acquisitionCosts($family, $fiscalYear),
        ];
        $costs = [];

        foreach (['qualifying_rd_internal_costs', 'qualifying_rd_unrelated_outsourced_costs', 'non_qualifying_related_party_rd_costs', 'ip_acquisition_costs'] as $key) {
            $costs[$key] = round((float) match (true) {
                isset($overrides[$key]) && $overrides[$key] !== '' => $overrides[$key],
                in_array($key, self::MANUAL_COSTS, true) => $existing !== null ? $existing->{$key} : 0,
                default => $auto[$key],
            }, 2);
        }

        $nexus = $this->calculator->nexusRatio(
            $costs['qualifying_rd_internal_costs'],
            $costs['qualifying_rd_unrelated_outsourced_costs'],
            $costs['non_qualifying_related_party_rd_costs'],
            $costs['ip_acquisition_costs'],
        );

        $grossIncome = isset($overrides['eligible_ip_gross_income']) && $overrides['eligible_ip_gross_income'] !== ''
            ? round((float) $overrides['eligible_ip_gross_income'], 2)
            : $this->ipIncome($family, $fiscalYear, $currency);
        $expenses = $this->ipExpenses($family, $fiscalYear, $currency);
        $netProfit = isset($overrides['eligible_ip_net_profit']) && $overrides['eligible_ip_net_profit'] !== ''
            ? round((float) $overrides['eligible_ip_net_profit'], 2)
            : round(max(0.0, $grossIncome - $costs['qualifying_rd_internal_costs'] - $costs['qualifying_rd_unrelated_outsourced_costs'] - $costs['non_qualifying_related_party_rd_costs'] - $expenses), 2);

        $qualifying = $costs['qualifying_rd_internal_costs'] + $costs['qualifying_rd_unrelated_outsourced_costs'];
        $ch = null;
        $it = null;

        if ($taxRegime === TaxRegime::CH_LAID_ART_24A_CANTONAL) {
            $relief = isset($overrides['ch_cantonal_relief_percentage']) && $overrides['ch_cantonal_relief_percentage'] !== ''
                ? (float) $overrides['ch_cantonal_relief_percentage']
                : ($existing?->ch_cantonal_relief_percentage !== null ? (float) $existing->ch_cantonal_relief_percentage : null);
            $ch = $this->calculator->swiss($netProfit, $nexus, $relief, $qualifying);
        } else {
            $it = $this->calculator->italian($this->costsByYear($family, $fiscalYear, $qualifying), $fiscalYear, $this->grantYear($family));
        }

        return [
            'ip_family_id' => (string) $family->id,
            'fiscal_year' => $fiscalYear,
            'tax_regime' => $taxRegime->value,
            'currency' => $currency,
            'costs' => $costs,
            'sources' => [
                'internal' => ['origin' => isset($overrides['qualifying_rd_internal_costs']) ? 'manual' : 'timesheets', 'rd_project_id' => $family->rd_project_id],
                'acquisition' => ['origin' => isset($overrides['ip_acquisition_costs']) ? 'manual' : 'fixed_assets'],
                'income' => ['origin' => isset($overrides['eligible_ip_gross_income']) ? 'manual' : 'royalty_statements'],
                'expenses' => $expenses,
            ],
            'oecd_nexus_ratio' => $nexus,
            'eligible_ip_gross_income' => $grossIncome,
            'eligible_ip_net_profit' => $netProfit,
            'ch' => $ch,
            'it' => $it,
            'grant_year' => $this->grantYear($family),
            'estimated_tax_saving_amount' => $ch['estimated_tax_saving'] ?? $it['estimated_tax_saving'] ?? 0.0,
        ];
    }

    /**
     * Saves the calculation as the ledger of the family, the year and the regime. A sealed dossier freezes the ledger.
     *
     * @param  array<string, mixed>  $overrides
     *
     * @throws IntellectualPropertyException dossier_sealed
     */
    public function save(string $familyId, int $fiscalYear, string $regime, array $overrides, ?string $userId): IpPatentBoxLedger
    {
        $taxRegime = TaxRegime::from($regime);
        $existing = $this->ledgerOf($familyId, $fiscalYear, $taxRegime);

        if ($existing?->penalty_protection_dossier_status === DossierStatus::TIMESTAMPED_ARCHIVED) {
            throw IntellectualPropertyException::because('dossier_sealed');
        }

        $result = $this->compute($familyId, $fiscalYear, $regime, $overrides);
        $ch = (array) ($result['ch'] ?? []);
        $it = (array) ($result['it'] ?? []);

        $payload = $result['costs'] + [
            'oecd_nexus_ratio' => $result['oecd_nexus_ratio'],
            'eligible_ip_gross_income' => $result['eligible_ip_gross_income'],
            'eligible_ip_net_profit' => $result['eligible_ip_net_profit'],
            'ch_cantonal_relief_percentage' => $ch['relief_pct'] ?? null,
            'ch_tax_exempt_ip_income' => $ch['tax_exempt_ip_income'] ?? 0,
            'ch_rd_super_deduction_extra_amount' => $ch['rd_super_deduction_extra'] ?? 0,
            'it_super_deduction_110_amount' => $it['super_deduction_amount'] ?? 0,
            'it_recapture_8yr_tracking' => $it === [] ? null : $it['tracking'],
            'estimated_tax_saving_amount' => $result['estimated_tax_saving_amount'],
            'currency' => $result['currency'],
        ];

        if ($existing !== null) {
            // The numbers changed, the dossier built on the old ones is stale.
            $existing->update($payload + ['penalty_protection_dossier_status' => DossierStatus::IN_PROGRESS->value, 'digital_timestamp_hash' => null, 'dossier_snapshot' => null]);
            $ledger = $existing;
        } else {
            $ledger = IpPatentBoxLedger::query()->create($payload + [
                'ip_family_id' => $familyId,
                'fiscal_year' => $fiscalYear,
                'tax_regime' => $taxRegime->value,
                'penalty_protection_dossier_status' => DossierStatus::IN_PROGRESS->value,
                'created_by' => $userId,
            ]);
        }

        $this->portfolio->family($familyId)->update(['oecd_nexus_ratio' => $result['oecd_nexus_ratio']]);

        return $ledger->refresh();
    }

    /**
     * @param  array<string, mixed>  $filters  family_id, fiscal_year, tax_regime
     * @return Collection<int, IpPatentBoxLedger>
     */
    public function ledgers(array $filters): Collection
    {
        return IpPatentBoxLedger::query()
            ->with('family:id,code,title')
            ->when($filters['family_id'] ?? null, static fn ($query, string $id) => $query->where('ip_family_id', $id))
            ->when($filters['fiscal_year'] ?? null, static fn ($query, mixed $year) => $query->where('fiscal_year', (int) $year))
            ->when($filters['tax_regime'] ?? null, static fn ($query, string $regime) => $query->where('tax_regime', $regime))
            ->orderByDesc('fiscal_year')
            ->limit(500)
            ->get();
    }

    /**
     * @throws IntellectualPropertyException ledger_not_found
     */
    public function ledger(string $id): IpPatentBoxLedger
    {
        return IpPatentBoxLedger::query()->find($id) ?? throw IntellectualPropertyException::because('ledger_not_found', [], 404);
    }

    /**
     * Builds the documentation dossier, hashes it (SHA-256 of the canonical JSON) and makes the ledger ready for the time stamp.
     *
     * @throws IntellectualPropertyException dossier_sealed
     */
    public function generateDossier(string $ledgerId): IpPatentBoxLedger
    {
        $ledger = $this->ledger($ledgerId);

        if ($ledger->penalty_protection_dossier_status === DossierStatus::TIMESTAMPED_ARCHIVED) {
            throw IntellectualPropertyException::because('dossier_sealed');
        }

        $snapshot = $this->snapshot($ledger);

        $ledger->update([
            'dossier_snapshot' => $snapshot,
            'digital_timestamp_hash' => $this->integrity->hash($snapshot),
            'penalty_protection_dossier_status' => DossierStatus::READY_FOR_TIMESTAMP->value,
        ]);

        return $ledger->refresh();
    }

    /**
     * Seals the dossier: the hash is time-stamped by the provider of the company (RFC 3161 authority when configured) and the ledger is archived.
     * The local clock provider issues no qualified time stamp; the flag on the ledger says so.
     *
     * @throws IntellectualPropertyException dossier_not_ready | dossier_tampered
     */
    public function seal(string $ledgerId): IpPatentBoxLedger
    {
        $ledger = $this->ledger($ledgerId);

        if ($ledger->penalty_protection_dossier_status !== DossierStatus::READY_FOR_TIMESTAMP || $ledger->dossier_snapshot === null || $ledger->digital_timestamp_hash === null) {
            throw IntellectualPropertyException::because('dossier_not_ready');
        }

        if (! $this->integrity->verify($ledger->dossier_snapshot, $ledger->digital_timestamp_hash)) {
            throw IntellectualPropertyException::because('dossier_tampered');
        }

        $token = $this->timestamps->timestamp($ledger->digital_timestamp_hash);

        $ledger->update([
            'penalty_protection_dossier_status' => DossierStatus::TIMESTAMPED_ARCHIVED->value,
            'digital_timestamp_at' => $token->issuedAt->format('Y-m-d H:i:s'),
            'digital_timestamp_provider' => $token->provider,
            'digital_timestamp_token' => $token->token,
            'digital_timestamp_qualified' => $token->qualified,
        ]);

        return $ledger->refresh();
    }

    /**
     * Recomputes the hash of the stored snapshot.
     *
     * @return array{valid: bool, expected_hash: string|null, actual_hash: string|null, status: string, timestamp_at: string|null, provider: string|null, qualified: bool}
     */
    public function verify(string $ledgerId): array
    {
        $ledger = $this->ledger($ledgerId);
        $actual = $ledger->dossier_snapshot !== null ? $this->integrity->hash($ledger->dossier_snapshot) : null;

        return [
            'valid' => $actual !== null && $ledger->digital_timestamp_hash !== null && hash_equals($ledger->digital_timestamp_hash, $actual),
            'expected_hash' => $ledger->digital_timestamp_hash,
            'actual_hash' => $actual,
            'status' => $ledger->penalty_protection_dossier_status->value,
            'timestamp_at' => $ledger->digital_timestamp_at?->toIso8601String(),
            'provider' => $ledger->digital_timestamp_provider,
            'qualified' => $ledger->digital_timestamp_qualified,
        ];
    }

    private function ledgerOf(string $familyId, int $fiscalYear, TaxRegime $regime): ?IpPatentBoxLedger
    {
        return IpPatentBoxLedger::query()->where('ip_family_id', $familyId)->where('fiscal_year', $fiscalYear)->where('tax_regime', $regime->value)->first();
    }

    /**
     * a: cost of the approved timesheets of the R&D project of the family.
     */
    private function internalCosts(IpFamily $family, int $year): float
    {
        if ($family->rd_project_id === null) {
            return 0.0;
        }

        return round((float) ProjectTimesheet::query()
            ->where('project_id', $family->rd_project_id)
            ->where('status', 'approved')
            ->whereBetween('work_date', [$year.'-01-01', $year.'-12-31'])
            ->sum('total_cost'), 2);
    }

    /**
     * d: purchase cost of the intangible assets linked to the filings, acquired in the year.
     */
    private function acquisitionCosts(IpFamily $family, int $year): float
    {
        $assetIds = $family->filings()->whereNotNull('intangible_asset_id')->pluck('intangible_asset_id')->all();

        if ($assetIds === []) {
            return 0.0;
        }

        return round((float) FixedAsset::query()->whereIn('id', $assetIds)->where('acquisition_type', 'purchase')
            ->whereBetween('acquisition_date', [$year.'-01-01', $year.'-12-31'])->sum('acquisition_cost'), 2);
    }

    /**
     * Royalties earned in the year by the outgoing agreements that license the family (confirmed statements, same currency).
     */
    private function ipIncome(IpFamily $family, int $year, string $currency): float
    {
        $agreementIds = IpLicensingAgreement::query()->where('direction', AgreementDirection::LICENSING_OUT->value)->where('currency', $currency)->get()
            ->filter(static fn (IpLicensingAgreement $agreement): bool => in_array((string) $family->id, (array) $agreement->ip_family_ids, true))
            ->map(static fn (IpLicensingAgreement $agreement): string => (string) $agreement->id)
            ->all();

        if ($agreementIds === []) {
            return 0.0;
        }

        return round((float) IpRoyaltyStatement::query()->whereIn('agreement_id', $agreementIds)
            ->whereIn('status', [StatementStatus::CONFIRMED->value, StatementStatus::INVOICED->value, StatementStatus::SETTLED->value])
            ->whereBetween('period_end', [$year.'-01-01', $year.'-12-31'])
            ->sum('calculated_royalty_amount'), 2);
    }

    /**
     * Maintenance costs of the right in the year: annuities and renewals paid and inventor awards paid.
     */
    private function ipExpenses(IpFamily $family, int $year, string $currency): float
    {
        $filingIds = $family->filings()->pluck('id')->all();
        $rows = IpAnnuitySchedule::query()->whereIn('ip_national_filing_id', $filingIds)->where('currency', $currency)
            ->whereBetween('paid_date', [$year.'-01-01', $year.'-12-31'])->get(['official_fee_amount', 'attorney_fee_amount']);
        $annuities = (float) $rows->sum('official_fee_amount') + (float) $rows->sum('attorney_fee_amount');
        $awards = (float) IpInventorAward::query()->where('ip_family_id', $family->id)->where('currency', $currency)
            ->where('payment_status', AwardPaymentStatus::PAID->value)->whereBetween('paid_date', [$year.'-01-01', $year.'-12-31'])->sum('award_amount');

        return round($annuities + $awards, 2);
    }

    /**
     * Earliest grant of the family (year of the first registration / grant date).
     */
    private function grantYear(IpFamily $family): ?int
    {
        $date = $family->filings()->whereNotNull('registration_grant_date')->min('registration_grant_date');

        return $date === null ? null : CarbonImmutable::parse((string) $date)->year;
    }

    /**
     * Qualifying costs (a + b) of the recapture window: the year itself from the current calculation, earlier years from their saved ledger or, when
     * there is none, from the approved timesheets.
     *
     * @return array<int, float>
     */
    private function costsByYear(IpFamily $family, int $year, float $currentQualifying): array
    {
        $window = (int) config('intellectual_property.patent_box.it.recapture_years');
        $costs = [$year => $currentQualifying];

        for ($previous = $year - $window; $previous < $year; $previous++) {
            $ledger = $this->ledgerOf((string) $family->id, $previous, TaxRegime::IT_DL_146_2021_SUPER_DEDUCTION_110);
            $costs[$previous] = $ledger !== null
                ? round((float) $ledger->qualifying_rd_internal_costs + (float) $ledger->qualifying_rd_unrelated_outsourced_costs, 2)
                : $this->internalCosts($family, $previous);
        }

        return $costs;
    }

    /**
     * @return array<string, mixed>
     */
    private function snapshot(IpPatentBoxLedger $ledger): array
    {
        $family = $this->portfolio->family((string) $ledger->ip_family_id);
        $year = (int) $ledger->fiscal_year;
        $timesheets = $family->rd_project_id === null ? collect() : ProjectTimesheet::query()
            ->where('project_id', $family->rd_project_id)->where('status', 'approved')
            ->whereBetween('work_date', [$year.'-01-01', $year.'-12-31'])
            ->get(['user_id', 'hours_worked', 'total_cost']);

        return [
            'schema_version' => 1,
            'document' => 'patent_box_documentation_dossier',
            'regime' => $ledger->tax_regime->value,
            'legal_basis' => $ledger->tax_regime === TaxRegime::CH_LAID_ART_24A_CANTONAL
                ? ['Art. 24a-24b LAID', 'Art. 25a LAID', 'OECD BEPS Action 5 (modified nexus approach)']
                : ['D.L. 146/2021 art. 6', 'Provvedimento Agenzia delle Entrate 15 febbraio 2022 n. 48243', 'OECD BEPS Action 5 (modified nexus approach)'],
            'fiscal_year' => $year,
            'generated_at' => now()->toIso8601String(),
            'family' => [
                'code' => $family->code,
                'title' => $family->title,
                'ip_type' => $family->ip_type->value,
                'status' => $family->status->value,
                'earliest_priority_date' => $family->earliest_priority_date?->toDateString(),
                'rd_project_id' => $family->rd_project_id,
                'protected_product_skus' => $family->protected_product_skus ?? [],
            ],
            'filings' => $family->filings()->orderBy('filing_date')->get()->map(static fn ($filing): array => [
                'office' => $filing->jurisdiction_office->value,
                'country' => $filing->country_code,
                'application_number' => $filing->application_number,
                'filing_date' => $filing->filing_date->toDateString(),
                'grant_number' => $filing->registration_grant_number,
                'grant_date' => $filing->registration_grant_date?->toDateString(),
                'status' => $filing->status->value,
            ])->all(),
            'costs' => [
                'a_internal_rd' => (float) $ledger->qualifying_rd_internal_costs,
                'b_unrelated_outsourced_rd' => (float) $ledger->qualifying_rd_unrelated_outsourced_costs,
                'c_related_party_rd' => (float) $ledger->non_qualifying_related_party_rd_costs,
                'd_ip_acquisition' => (float) $ledger->ip_acquisition_costs,
                'currency' => $ledger->currency,
            ],
            'timesheet_evidence' => [
                'entries' => $timesheets->count(),
                'hours' => round((float) $timesheets->sum('hours_worked'), 2),
                'cost' => round((float) $timesheets->sum('total_cost'), 2),
                'people' => $timesheets->pluck('user_id')->unique()->count(),
            ],
            'nexus' => [
                'formula' => 'min(1, (a + b) x 1.30 / (a + b + c + d))',
                'ratio' => (float) $ledger->oecd_nexus_ratio,
            ],
            'income' => [
                'eligible_ip_gross_income' => (float) $ledger->eligible_ip_gross_income,
                'eligible_ip_net_profit' => (float) $ledger->eligible_ip_net_profit,
            ],
            'result' => [
                'ch_cantonal_relief_percentage' => $ledger->ch_cantonal_relief_percentage !== null ? (float) $ledger->ch_cantonal_relief_percentage : null,
                'ch_tax_exempt_ip_income' => (float) $ledger->ch_tax_exempt_ip_income,
                'ch_rd_super_deduction_extra_amount' => (float) $ledger->ch_rd_super_deduction_extra_amount,
                'it_super_deduction_110_amount' => (float) $ledger->it_super_deduction_110_amount,
                'it_recapture_8yr_tracking' => $ledger->it_recapture_8yr_tracking ?? [],
                'estimated_tax_saving_amount' => (float) $ledger->estimated_tax_saving_amount,
            ],
            'reference_parameters' => (array) config('intellectual_property.patent_box'),
        ];
    }
}
