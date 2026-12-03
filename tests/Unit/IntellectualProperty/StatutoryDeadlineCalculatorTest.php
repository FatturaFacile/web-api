<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\IntellectualProperty\Domain\Enums\AnnuityPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\IpType;
use Modules\IntellectualProperty\Domain\Enums\JurisdictionOffice;
use Modules\IntellectualProperty\Domain\Services\StatutoryDeadlineCalculator;

function ipDeadlines(): StatutoryDeadlineCalculator
{
    return StatutoryDeadlineCalculator::fromConfig();
}

it('gives a Paris Convention window of 12 months to patents and utility models and 6 months to designs and trademarks', function (): void {
    $priority = CarbonImmutable::parse('2024-03-15');

    expect(ipDeadlines()->priorityDeadline(IpType::PATENT, $priority)?->toDateString())->toBe('2025-03-15')
        ->and(ipDeadlines()->priorityDeadline(IpType::UTILITY_MODEL, $priority)?->toDateString())->toBe('2025-03-15')
        ->and(ipDeadlines()->priorityDeadline(IpType::INDUSTRIAL_DESIGN, $priority)?->toDateString())->toBe('2024-09-15')
        ->and(ipDeadlines()->priorityDeadline(IpType::TRADEMARK, $priority)?->toDateString())->toBe('2024-09-15')
        ->and(ipDeadlines()->priorityDeadline(IpType::DOMAIN_NAME, $priority))->toBeNull();
});

it('does not overflow the month end when the window ends in a shorter month', function (): void {
    expect(ipDeadlines()->priorityDeadline(IpType::TRADEMARK, CarbonImmutable::parse('2024-08-31'))?->toDateString())->toBe('2025-02-28');
});

it('enters the PCT national phase after 30 months, 31 for the EPO and the extended countries', function (): void {
    $priority = CarbonImmutable::parse('2024-01-31');

    expect(ipDeadlines()->pctNationalPhaseDeadline(JurisdictionOffice::IPI_CH, 'CH', $priority)->toDateString())->toBe('2026-07-31')
        ->and(ipDeadlines()->pctNationalPhaseDeadline(JurisdictionOffice::UIBM_IT, 'IT', $priority)->toDateString())->toBe('2026-07-31')
        ->and(ipDeadlines()->pctNationalPhaseDeadline(JurisdictionOffice::EPO, 'EP', $priority)->toDateString())->toBe('2026-08-31')
        ->and(ipDeadlines()->pctNationalPhaseDeadline(JurisdictionOffice::OTHER, 'lu', $priority)->toDateString())->toBe('2026-08-31');
});

it('generates the annuities of a patent up to year 20 from the first annuity year of the office', function (): void {
    $filing = CarbonImmutable::parse('2025-03-10');

    $epo = ipDeadlines()->schedule(IpType::PATENT, JurisdictionOffice::EPO, $filing);
    $ipi = ipDeadlines()->schedule(IpType::PATENT, JurisdictionOffice::IPI_CH, $filing);

    expect($epo)->toHaveCount(18)
        ->and($epo[0]['annuity_year_or_cycle'])->toBe(3)
        ->and($epo[0]['fee_type'])->toBe('PATENT_ANNUITY')
        ->and($epo[0]['due_date'])->toBe('2027-03-31')
        ->and($epo[17]['annuity_year_or_cycle'])->toBe(20)
        ->and($epo[17]['due_date'])->toBe('2044-03-31')
        ->and($ipi)->toHaveCount(17)
        ->and($ipi[0]['annuity_year_or_cycle'])->toBe(4)
        ->and($ipi[0]['currency'])->toBe('CHF');
});

it('adds a six month grace period ending on a month end and the late surcharge of the office', function (): void {
    $rows = ipDeadlines()->schedule(IpType::PATENT, JurisdictionOffice::EPO, CarbonImmutable::parse('2025-03-10'));

    expect($rows[0]['grace_period_end_date'])->toBe('2027-09-30')
        ->and($rows[0]['late_surcharge_amount'])->toBe(round($rows[0]['official_fee_amount'] * 0.5, 2))
        ->and($rows[0]['attorney_fee_amount'])->toBe(150.0);
});

it('raises the 90, 60 and 30 day alert dates before the due date', function (): void {
    $alerts = ipDeadlines()->alertDates(CarbonImmutable::parse('2027-03-31'));

    expect($alerts[90]->toDateString())->toBe('2026-12-31')
        ->and($alerts[60]->toDateString())->toBe('2027-01-30')
        ->and($alerts[30]->toDateString())->toBe('2027-03-01');
});

it('renews a trademark every 10 years up to 30 and a design every 5 years up to 25', function (): void {
    $marks = ipDeadlines()->schedule(IpType::TRADEMARK, JurisdictionOffice::EUIPO, CarbonImmutable::parse('2021-06-01'));
    $designs = ipDeadlines()->schedule(IpType::INDUSTRIAL_DESIGN, JurisdictionOffice::EUIPO, CarbonImmutable::parse('2023-07-10'));

    expect(array_column($marks, 'annuity_year_or_cycle'))->toBe([10, 20, 30])
        ->and($marks[0]['fee_type'])->toBe('TRADEMARK_RENEWAL')
        ->and($marks[0]['due_date'])->toBe('2031-06-30')
        ->and(array_column($designs, 'annuity_year_or_cycle'))->toBe([5, 10, 15, 20, 25])
        ->and($designs[0]['fee_type'])->toBe('DESIGN_RENEWAL')
        ->and(ipDeadlines()->schedule(IpType::DOMAIN_NAME, JurisdictionOffice::OTHER, CarbonImmutable::parse('2024-01-01')))->toBe([]);
});

it('moves an open annuity through upcoming, due soon, grace period and lapsed', function (): void {
    $due = CarbonImmutable::parse('2027-03-31');
    $grace = CarbonImmutable::parse('2027-09-30');
    $calculator = ipDeadlines();

    expect($calculator->statusOn($due, $grace, CarbonImmutable::parse('2026-12-30')))->toBe(AnnuityPaymentStatus::UPCOMING)
        ->and($calculator->statusOn($due, $grace, CarbonImmutable::parse('2026-12-31')))->toBe(AnnuityPaymentStatus::DUE_SOON)
        ->and($calculator->statusOn($due, $grace, CarbonImmutable::parse('2027-03-31')))->toBe(AnnuityPaymentStatus::DUE_SOON)
        ->and($calculator->statusOn($due, $grace, CarbonImmutable::parse('2027-04-01')))->toBe(AnnuityPaymentStatus::IN_GRACE_PERIOD)
        ->and($calculator->statusOn($due, $grace, CarbonImmutable::parse('2027-09-30')))->toBe(AnnuityPaymentStatus::IN_GRACE_PERIOD)
        ->and($calculator->statusOn($due, $grace, CarbonImmutable::parse('2027-10-01')))->toBe(AnnuityPaymentStatus::LAPSED);
});
