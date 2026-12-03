<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\IntellectualProperty\Application\Services\SalesAggregator;
use Modules\IntellectualProperty\Domain\Enums\AgreementDirection;
use Modules\IntellectualProperty\Domain\Enums\AnnuityPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\StatementStatus;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;
use Modules\IntellectualProperty\Models\IpNationalFiling;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;

/**
 * Read models of the IP portal: KPI dashboard, world coverage map and the patent - catalog product - protected revenue traceability matrix.
 */
final class IpQueries
{
    private const array ACTIVE_STATUSES = [IpStatus::FILED, IpStatus::PUBLISHED, IpStatus::GRANTED_REGISTERED, IpStatus::OPPOSED];

    public function __construct(private readonly SalesAggregator $sales) {}

    /**
     * @return array<string, mixed>
     */
    public function dashboard(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $families = IpFamily::query()->get();
        $skus = $families->flatMap(static fn (IpFamily $family): array => $family->protected_product_skus ?? [])->unique()->values()->all();
        $quarterStart = $today->startOfQuarter();
        $quarterEnd = $today->endOfQuarter()->startOfDay();

        $open = IpAnnuitySchedule::query()
            ->whereNotIn('payment_status', [AnnuityPaymentStatus::PAID->value, AnnuityPaymentStatus::WAIVED_ABANDONED->value, AnnuityPaymentStatus::LAPSED->value])
            ->get(['id', 'due_date', 'payment_status']);

        $window = ['d90' => 0, 'd60' => 0, 'd30' => 0, 'grace' => 0];

        foreach ($open as $row) {
            $days = (int) $today->diffInDays(CarbonImmutable::parse($row->due_date), false);

            if ($row->payment_status === AnnuityPaymentStatus::IN_GRACE_PERIOD) {
                $window['grace']++;

                continue;
            }

            foreach ([90 => 'd90', 60 => 'd60', 30 => 'd30'] as $limit => $key) {
                $window[$key] += $days >= 0 && $days <= $limit ? 1 : 0;
            }
        }

        $royalties = ['receivable' => [], 'payable' => []];
        $directions = IpLicensingAgreement::query()->pluck('direction', 'id');

        IpRoyaltyStatement::query()
            ->whereIn('status', [StatementStatus::CONFIRMED->value, StatementStatus::INVOICED->value, StatementStatus::SETTLED->value])
            ->whereBetween('period_end', [$quarterStart->toDateString(), $quarterEnd->toDateString()])
            ->get(['agreement_id', 'currency', 'net_settlement_amount'])
            ->each(static function (IpRoyaltyStatement $statement) use (&$royalties, $directions): void {
                $direction = $directions[$statement->agreement_id] ?? null;
                $key = ($direction instanceof AgreementDirection ? $direction : AgreementDirection::tryFrom((string) $direction)) === AgreementDirection::LICENSING_IN ? 'payable' : 'receivable';
                $royalties[$key][$statement->currency] = round(($royalties[$key][$statement->currency] ?? 0.0) + (float) $statement->net_settlement_amount, 2);
            });

        $year = (int) (IpPatentBoxLedger::query()->max('fiscal_year') ?? $today->year);
        $savings = [];

        IpPatentBoxLedger::query()->where('fiscal_year', $year)->get(['currency', 'estimated_tax_saving_amount'])->each(static function (IpPatentBoxLedger $ledger) use (&$savings): void {
            $savings[$ledger->currency] = round(($savings[$ledger->currency] ?? 0.0) + (float) $ledger->estimated_tax_saving_amount, 2);
        });

        return [
            'active_families' => $families->filter(static fn (IpFamily $family): bool => in_array($family->status, self::ACTIVE_STATUSES, true))->count(),
            'total_families' => $families->count(),
            'alert_window' => $window,
            'protected_revenue' => (object) $this->sales->revenueByCurrency($skus, $today->subYear()->addDay(), $today),
            'quarter' => ['start' => $quarterStart->toDateString(), 'end' => $quarterEnd->toDateString()],
            'quarterly_net_royalties' => ['receivable' => (object) $royalties['receivable'], 'payable' => (object) $royalties['payable']],
            'patent_box_savings' => ['fiscal_year' => $year, 'amounts' => (object) $savings],
            'upcoming_deadlines' => $this->upcoming($today),
        ];
    }

    /**
     * Protection status per country / regional code: GRANTED (registered), PENDING (filed, published, opposed), EXPIRING (annuity due, in grace period or the
     * right expires within a year) or NONE. EXPIRING wins over the other states, GRANTED over PENDING.
     *
     * @return list<array<string, mixed>>
     */
    public function coverageMap(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $urgent = IpAnnuitySchedule::query()
            ->whereIn('payment_status', [AnnuityPaymentStatus::DUE_SOON->value, AnnuityPaymentStatus::IN_GRACE_PERIOD->value])
            ->pluck('ip_national_filing_id')->flip();
        $map = [];

        IpNationalFiling::query()->with('family:id,code,title,ip_type')->get()->each(function (IpNationalFiling $filing) use (&$map, $urgent, $today): void {
            if (in_array($filing->status, [IpStatus::ABANDONED, IpStatus::LAPSED_EXPIRED, IpStatus::DRAFT], true)) {
                return;
            }

            $country = (string) $filing->country_code;
            $expiring = $urgent->has((string) $filing->id)
                || ($filing->expiration_date !== null && CarbonImmutable::parse($filing->expiration_date)->between($today, $today->addYear()));
            $state = match (true) {
                $expiring => 'EXPIRING',
                $filing->status === IpStatus::GRANTED_REGISTERED => 'GRANTED',
                default => 'PENDING',
            };

            $map[$country] ??= ['country_code' => $country, 'status' => 'NONE', 'filings' => []];
            $map[$country]['status'] = $this->stronger($map[$country]['status'], $state);
            $map[$country]['filings'][] = [
                'id' => (string) $filing->id,
                'family_code' => $filing->family?->code,
                'family_title' => $filing->family?->title,
                'office' => $filing->jurisdiction_office->value,
                'application_number' => $filing->application_number,
                'registration_grant_number' => $filing->registration_grant_number,
                'status' => $filing->status->value,
                'expiration_date' => $filing->expiration_date?->toDateString(),
            ];
        });

        ksort($map);

        return array_values($map);
    }

    /**
     * Each family with its catalog SKUs, the capitalised value of its intangible assets, the protected revenue of the last twelve months and the nexus ratio.
     *
     * @return list<array<string, mixed>>
     */
    public function traceability(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $rows = [];

        foreach (IpFamily::query()->with('filings:id,ip_family_id,intangible_asset_id')->orderBy('code')->get() as $family) {
            $skus = $family->protected_product_skus ?? [];
            $assetIds = $family->filings->pluck('intangible_asset_id')->filter()->unique()->values()->all();

            $rows[] = [
                'family_id' => (string) $family->id,
                'code' => $family->code,
                'title' => $family->title,
                'ip_type' => $family->ip_type->value,
                'status' => $family->status->value,
                'skus' => $skus,
                'asset_ids' => $assetIds,
                'asset_value' => $assetIds === [] ? 0.0 : round((float) FixedAsset::query()->whereIn('id', $assetIds)->sum('capitalized_cost'), 2),
                'protected_revenue' => (object) $this->sales->revenueByCurrency($skus, $today->subYear()->addDay(), $today),
                'oecd_nexus_ratio' => $family->oecd_nexus_ratio !== null ? (float) $family->oecd_nexus_ratio : null,
            ];
        }

        return $rows;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function upcoming(CarbonImmutable $today): array
    {
        return IpAnnuitySchedule::query()->with('filing:id,ip_family_id,application_number,country_code,jurisdiction_office')
            ->whereNotIn('payment_status', [AnnuityPaymentStatus::PAID->value, AnnuityPaymentStatus::WAIVED_ABANDONED->value, AnnuityPaymentStatus::LAPSED->value])
            ->whereDate('due_date', '<=', $today->addDays(120)->toDateString())
            ->orderBy('due_date')
            ->limit(10)
            ->get()
            ->map(static fn (IpAnnuitySchedule $row): array => [
                'id' => (string) $row->id,
                'filing_id' => (string) $row->ip_national_filing_id,
                'application_number' => $row->filing?->application_number,
                'country_code' => $row->filing?->country_code,
                'fee_type' => $row->fee_type->value,
                'cycle' => $row->annuity_year_or_cycle,
                'due_date' => $row->due_date->toDateString(),
                'grace_period_end_date' => $row->grace_period_end_date->toDateString(),
                'payment_status' => $row->payment_status->value,
                'amount' => round((float) $row->official_fee_amount + (float) $row->attorney_fee_amount, 2),
                'currency' => $row->currency,
            ])->all();
    }

    private function stronger(string $current, string $candidate): string
    {
        $rank = ['NONE' => 0, 'PENDING' => 1, 'GRANTED' => 2, 'EXPIRING' => 3];

        return $rank[$candidate] > $rank[$current] ? $candidate : $current;
    }
}
