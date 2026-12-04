<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use Carbon\CarbonImmutable;
use Modules\CorporateInsurance\Domain\Enums\ClaimStatus;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CorporatePolicy;

/**
 * Read model of the insurance dashboard: annual insured premiums (by currency), active policies, the cancellation deadlines by alert level, the
 * uninsured assets and the open claims with their reserve (what the insurers are expected to pay and has not been collected).
 */
final class InsuranceDashboard
{
    public function __construct(private readonly PolicyService $policies, private readonly CoverageService $coverage) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $active = CorporatePolicy::query()->where('status', PolicyStatus::Active->value)->get();

        $premiums = [];

        foreach ($active as $policy) {
            $currency = (string) $policy->currency;
            $premiums[$currency] ??= ['currency' => $currency, 'net' => '0.00', 'gross' => '0.00'];
            $premiums[$currency]['net'] = bcadd($premiums[$currency]['net'], (string) $policy->provisional_premium, 2);
            $premiums[$currency]['gross'] = bcadd($premiums[$currency]['gross'], (string) $policy->gross_premium, 2);
        }

        $deadlines = ['90' => 0, '60' => 0, '30' => 0, 'lapsed' => 0];
        $upcoming = [];

        foreach ($this->policies->expiringAlerts($today) as $alert) {
            if ($alert['alert_level'] !== null) {
                $deadlines[(string) $alert['alert_level']] = ($deadlines[(string) $alert['alert_level']] ?? 0) + 1;
            }

            if ($alert['lapsed']) {
                $deadlines['lapsed']++;
            }

            $upcoming[] = $alert;
        }

        $gaps = $this->coverage->gaps($today);
        $openStatuses = [ClaimStatus::Open->value, ClaimStatus::UnderAppraisal->value, ClaimStatus::Approved->value, ClaimStatus::PartiallySettled->value];
        $reserve = [];
        $openClaims = 0;

        foreach (CorporateClaim::query()->whereIn('status', $openStatuses)->get() as $claim) {
            $openClaims++;
            $currency = (string) $claim->currency;
            $reserve[$currency] ??= ['currency' => $currency, 'reserve' => '0.00', 'expected_indemnity' => '0.00'];
            // Appraised: the reserve is what the insurer still owes; not yet appraised: the first estimate of the damage.
            $expected = $claim->appraisal_recognized_amount === null ? (string) $claim->initial_damage_estimate : bcsub((string) $claim->net_indemnity_expected, (string) $claim->indemnity_collected, 2);
            $reserve[$currency]['reserve'] = bcadd($reserve[$currency]['reserve'], (string) $claim->initial_damage_estimate, 2);
            $reserve[$currency]['expected_indemnity'] = bcadd($reserve[$currency]['expected_indemnity'], $expected, 2);
        }

        return [
            'as_of' => $today->toDateString(),
            'active_policies' => $active->count(),
            'annual_premiums' => array_map(static fn (array $premium): array => ['currency' => $premium['currency'], 'net' => (float) $premium['net'], 'gross' => (float) $premium['gross']], array_values($premiums)),
            'cancellation_deadlines' => $deadlines,
            'upcoming_policies' => array_map(static fn (array $alert): array => ['policy_id' => (string) $alert['policy']->id, 'policy_number' => $alert['policy']->policy_number, 'insurer_name' => $alert['policy']->insurer_name] + array_diff_key($alert, ['policy' => 1]), $upcoming),
            'uninsured_assets' => count($gaps),
            'uninsured_by_type' => array_count_values(array_column($gaps, 'asset_type')),
            'open_claims' => $openClaims,
            'claims_reserve' => array_map(static fn (array $row): array => ['currency' => $row['currency'], 'reserve' => (float) $row['reserve'], 'expected_indemnity' => (float) $row['expected_indemnity']], array_values($reserve)),
        ];
    }
}
