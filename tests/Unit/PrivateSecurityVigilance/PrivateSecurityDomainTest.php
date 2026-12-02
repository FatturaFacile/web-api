<?php

declare(strict_types=1);

use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmOutcome;
use Modules\PrivateSecurityVigilance\Domain\Enums\BillingCycle;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\JurisdictionProfile;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ScanStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Domain\Services\AlarmSlaCalculator;
use Modules\PrivateSecurityVigilance\Domain\Services\GeoDistance;
use Modules\PrivateSecurityVigilance\Domain\Services\GuardCompliancePolicy;
use Modules\PrivateSecurityVigilance\Domain\Services\LicenseStatusCalculator;
use Modules\PrivateSecurityVigilance\Domain\Services\PatrolScanEvaluator;
use Modules\PrivateSecurityVigilance\Domain\Services\PatrolSchedule;
use Modules\PrivateSecurityVigilance\Domain\Services\VigilanceBillingCalculator;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\LicenseSnapshot;

function psDate(string $date): DateTimeImmutable
{
    return new DateTimeImmutable($date);
}

/**
 * @param  array<string, string>  $documents  type => expiry day
 * @return list<LicenseSnapshot>
 */
function psLicenses(array $documents, int $grace = 0): array
{
    return array_values(array_map(
        static fn (string $type, string $expiry): LicenseSnapshot => new LicenseSnapshot(DocumentType::from($type), psDate($expiry), $grace),
        array_keys($documents),
        $documents,
    ));
}

/** Every mandatory document of an armed Italian guard, valid until the end of 2027. */
function psArmedDocuments(array $overrides = []): array
{
    return array_merge([
        'prefectural_decree' => '2027-12-31',
        'firearm_carry_license' => '2027-12-31',
        'medical_fitness_certificate' => '2027-12-31',
        'shooting_range_qualification' => '2027-12-31',
    ], $overrides);
}

function psViolationCodes(object $report): array
{
    return array_map(static fn (array $violation): string => $violation['code'].':'.($violation['document_type'] ?? '-'), $report->violations);
}

// --- License status -------------------------------------------------------------------------------------------------

test('a document is valid until the end of its expiry day and expired the day after', function (): void {
    $calculator = new LicenseStatusCalculator;
    $license = new LicenseSnapshot(DocumentType::FIREARM_CARRY_LICENSE, psDate('2027-06-30'));

    expect($calculator->status($license, psDate('2027-06-30 23:59:00')))->toBe(VerificationStatus::EXPIRING_SOON)
        ->and($calculator->status($license, psDate('2027-07-01 00:00:00')))->toBe(VerificationStatus::EXPIRED)
        ->and($calculator->status($license, psDate('2027-03-01')))->toBe(VerificationStatus::VALID);
});

test('the expiring soon window is configurable and counts whole days', function (): void {
    $calculator = new LicenseStatusCalculator;
    $license = new LicenseSnapshot(DocumentType::MEDICAL_FITNESS_CERTIFICATE, psDate('2027-06-30'));

    expect($calculator->daysRemaining(psDate('2027-06-30'), psDate('2027-06-10 15:00')))->toBe(20)
        ->and($calculator->daysRemaining(psDate('2027-06-30'), psDate('2027-07-02')))->toBe(-2)
        ->and($calculator->status($license, psDate('2027-06-10'), 10))->toBe(VerificationStatus::VALID)
        ->and($calculator->status($license, psDate('2027-06-10'), 30))->toBe(VerificationStatus::EXPIRING_SOON);
});

test('grace days extend the validity and suspension or revocation never lapse by themselves', function (): void {
    $calculator = new LicenseStatusCalculator;
    $graced = new LicenseSnapshot(DocumentType::SHOOTING_RANGE_QUALIFICATION, psDate('2027-06-30'), 5);
    $suspended = new LicenseSnapshot(DocumentType::PREFECTURAL_DECREE, psDate('2030-01-01'), 0, VerificationStatus::SUSPENDED);
    $revoked = new LicenseSnapshot(DocumentType::PREFECTURAL_DECREE, psDate('2030-01-01'), 0, VerificationStatus::REVOKED);

    expect($calculator->status($graced, psDate('2027-07-05')))->toBe(VerificationStatus::EXPIRING_SOON)
        ->and($calculator->status($graced, psDate('2027-07-06')))->toBe(VerificationStatus::EXPIRED)
        ->and($calculator->daysOverdue($graced, psDate('2027-07-09')))->toBe(4)
        ->and($calculator->daysOverdue($graced, psDate('2027-07-01')))->toBe(0)
        ->and($calculator->status($suspended, psDate('2027-01-01')))->toBe(VerificationStatus::SUSPENDED)
        ->and($calculator->status($revoked, psDate('2027-01-01')))->toBe(VerificationStatus::REVOKED);
});

// --- Guard compliance policy (the hard blocking guardrail) -----------------------------------------------------------------

test('an armed shift needs the decree, the carry licence, the medical certificate and the shooting range qualification', function (): void {
    $policy = new GuardCompliancePolicy;

    expect(array_map(static fn (DocumentType $type): string => $type->value, $policy->requiredDocuments(JurisdictionProfile::IT_DM_269_2010, ServiceType::FIXED_GUARDING, true)))
        ->toEqualCanonicalizing(['medical_fitness_certificate', 'prefectural_decree', 'firearm_carry_license', 'shooting_range_qualification'])
        ->and(array_map(static fn (DocumentType $type): string => $type->value, $policy->requiredDocuments(JurisdictionProfile::IT_DM_269_2010, ServiceType::UNARMED_CONCIERGE, false)))
        ->toBe(['medical_fitness_certificate'])
        ->and(array_map(static fn (DocumentType $type): string => $type->value, $policy->requiredDocuments(JurisdictionProfile::CH_VSSU_CCL, ServiceType::MOBILE_PATROL, false)))
        ->toEqualCanonicalizing(['medical_fitness_certificate', 'prefectural_decree', 'vssu_training_certificate']);
});

test('a guard with every document valid on the last day of the shift may stand an armed shift', function (): void {
    $report = (new GuardCompliancePolicy)->evaluate(
        QualificationType::ARMED_GPG,
        JurisdictionProfile::IT_DM_269_2010,
        true,
        psLicenses(psArmedDocuments()),
        ServiceType::MOBILE_PATROL,
        true,
        psDate('2027-06-01 06:00'),
    );

    expect($report->eligible)->toBeTrue()->and($report->violations)->toBe([]);
});

test('every missing document is reported, not only the first one', function (): void {
    $report = (new GuardCompliancePolicy)->evaluate(
        QualificationType::ARMED_GPG,
        JurisdictionProfile::IT_DM_269_2010,
        true,
        psLicenses(['prefectural_decree' => '2027-12-31']),
        ServiceType::FIXED_GUARDING,
        true,
        psDate('2027-06-01'),
    );

    expect($report->eligible)->toBeFalse()
        ->and(psViolationCodes($report))->toEqualCanonicalizing([
            'document_missing:medical_fitness_certificate',
            'document_missing:firearm_carry_license',
            'document_missing:shooting_range_qualification',
        ]);
});

test('a document that expires before the end of the shift blocks it', function (): void {
    $policy = new GuardCompliancePolicy;
    $licenses = psLicenses(psArmedDocuments(['firearm_carry_license' => '2027-06-01']));

    $endsToday = $policy->evaluate(QualificationType::ARMED_GPG, JurisdictionProfile::IT_DM_269_2010, true, $licenses, ServiceType::FIXED_GUARDING, true, psDate('2027-06-01 23:00'));
    $endsTomorrow = $policy->evaluate(QualificationType::ARMED_GPG, JurisdictionProfile::IT_DM_269_2010, true, $licenses, ServiceType::FIXED_GUARDING, true, psDate('2027-06-02 06:00'));

    expect($endsToday->eligible)->toBeTrue()
        ->and($endsTomorrow->eligible)->toBeFalse()
        ->and($endsTomorrow->violations[0])->toMatchArray(['code' => 'document_expired', 'document_type' => 'firearm_carry_license', 'expiry_date' => '2027-06-01', 'days_overdue' => 1]);
});

test('a suspended or revoked document blocks the shift whatever its expiry', function (): void {
    $licenses = [
        new LicenseSnapshot(DocumentType::MEDICAL_FITNESS_CERTIFICATE, psDate('2030-01-01')),
        new LicenseSnapshot(DocumentType::PREFECTURAL_DECREE, psDate('2030-01-01'), 0, VerificationStatus::SUSPENDED),
        new LicenseSnapshot(DocumentType::FIREARM_CARRY_LICENSE, psDate('2030-01-01'), 0, VerificationStatus::REVOKED),
        new LicenseSnapshot(DocumentType::SHOOTING_RANGE_QUALIFICATION, psDate('2030-01-01')),
    ];

    $report = (new GuardCompliancePolicy)->evaluate(QualificationType::ARMED_GPG, JurisdictionProfile::IT_DM_269_2010, true, $licenses, ServiceType::FIXED_GUARDING, true, psDate('2027-06-01'));

    expect(psViolationCodes($report))->toEqualCanonicalizing(['document_suspended:prefectural_decree', 'document_revoked:firearm_carry_license']);
});

test('a renewed document clears the requirement even when the old one is still on file', function (): void {
    $licenses = psLicenses(psArmedDocuments());
    $licenses[] = new LicenseSnapshot(DocumentType::FIREARM_CARRY_LICENSE, psDate('2024-01-01'));

    $report = (new GuardCompliancePolicy)->evaluate(QualificationType::ARMED_GPG, JurisdictionProfile::IT_DM_269_2010, true, $licenses, ServiceType::FIXED_GUARDING, true, psDate('2027-06-01'));

    expect($report->eligible)->toBeTrue();
});

test('an unarmed guard cannot stand an armed shift and an inactive guard cannot stand any', function (): void {
    $policy = new GuardCompliancePolicy;
    $licenses = psLicenses(psArmedDocuments());

    $unarmed = $policy->evaluate(QualificationType::UNARMED_SECURITY, JurisdictionProfile::IT_DM_269_2010, true, $licenses, ServiceType::FIXED_GUARDING, true, psDate('2027-06-01'));
    $inactive = $policy->evaluate(QualificationType::ARMED_GPG, JurisdictionProfile::IT_DM_269_2010, false, $licenses, ServiceType::FIXED_GUARDING, false, psDate('2027-06-01'));

    expect(psViolationCodes($unarmed))->toBe(['not_armed_qualified:-'])
        ->and(psViolationCodes($inactive))->toBe(['guard_inactive:-']);
});

test('the Swiss profile needs the VSSU training certificate and the concierge service needs no decree', function (): void {
    $policy = new GuardCompliancePolicy;

    $without = $policy->evaluate(QualificationType::UNARMED_SECURITY, JurisdictionProfile::CH_VSSU_CCL, true, psLicenses(['medical_fitness_certificate' => '2027-12-31']), ServiceType::UNARMED_CONCIERGE, false, psDate('2027-06-01'));
    $with = $policy->evaluate(QualificationType::UNARMED_SECURITY, JurisdictionProfile::CH_VSSU_CCL, true, psLicenses(['medical_fitness_certificate' => '2027-12-31', 'vssu_training_certificate' => '2027-12-31']), ServiceType::UNARMED_CONCIERGE, false, psDate('2027-06-01'));

    expect(psViolationCodes($without))->toBe(['document_missing:vssu_training_certificate'])->and($with->eligible)->toBeTrue();
});

test('the compliance block is an RFC 7807 problem that lists the violations', function (): void {
    $exception = PrivateSecurityException::complianceBlocked([['code' => 'document_expired', 'document_type' => 'firearm_carry_license', 'expiry_date' => '2027-01-01', 'days_overdue' => 3]]);
    $response = $exception->render(request());

    expect($response->getStatusCode())->toBe(422)
        ->and($response->headers->get('Content-Type'))->toContain('application/problem+json')
        ->and($response->getData(true)['code'])->toBe('guard_not_compliant')
        ->and($response->getData(true)['violations'][0]['document_type'])->toBe('firearm_carry_license');
});

// --- Alarm SLA ------------------------------------------------------------------------------------------------------------

test('the SLA is measured from the alarm to the arrival of the guard', function (): void {
    $result = (new AlarmSlaCalculator)->measure(psDate('2027-01-10 02:00:00'), psDate('2027-01-10 02:04:30'), psDate('2027-01-10 02:13:00'), 15);

    expect($result)->toBe(['dispatch_reaction_seconds' => 270, 'travel_seconds' => 510, 'total_response_minutes' => 13.0, 'sla_met' => true]);
});

test('an arrival after the target breaches the SLA and the exact target meets it', function (): void {
    $calculator = new AlarmSlaCalculator;
    $received = psDate('2027-01-10 02:00:00');

    expect($calculator->measure($received, psDate('2027-01-10 02:05:00'), psDate('2027-01-10 02:15:00'), 15)['sla_met'])->toBeTrue()
        ->and($calculator->measure($received, psDate('2027-01-10 02:05:00'), psDate('2027-01-10 02:15:01'), 15)['sla_met'])->toBeFalse()
        ->and($calculator->measure($received, psDate('2027-01-10 02:05:00'), psDate('2027-01-10 02:20:30'), 15)['total_response_minutes'])->toBe(20.5);
});

test('the SLA stays unknown until the guard has arrived and without a target', function (): void {
    $calculator = new AlarmSlaCalculator;
    $received = psDate('2027-01-10 02:00:00');

    expect($calculator->measure($received, null, null, 15))->toBe(['dispatch_reaction_seconds' => null, 'travel_seconds' => null, 'total_response_minutes' => null, 'sla_met' => null])
        ->and($calculator->measure($received, psDate('2027-01-10 02:03:00'), null, 15)['sla_met'])->toBeNull()
        ->and($calculator->measure($received, psDate('2027-01-10 02:03:00'), psDate('2027-01-10 02:09:00'), null)['sla_met'])->toBeNull();
});

// --- Geo, schedule and scan evaluation ----------------------------------------------------------------------------------------

test('the haversine distance is exact at the poles of the scale and plausible for a short walk', function (): void {
    $geo = new GeoDistance;

    expect($geo->meters(45.0, 10.0, 45.0, 10.0))->toBe(0.0)
        ->and($geo->meters(0.0, 0.0, 0.0, 1.0))->toBeBetween(111_000.0, 111_400.0)
        ->and($geo->meters(45.4045, 10.9981, 45.4047, 10.9985))->toBeBetween(30.0, 45.0);
});

test('a night tour starts the next day when its time of day is before the start of the shift', function (): void {
    $schedule = new PatrolSchedule;

    expect($schedule->tourStart(psDate('2027-03-01 20:00'), '22:00')->format('Y-m-d H:i'))->toBe('2027-03-01 22:00')
        ->and($schedule->tourStart(psDate('2027-03-01 20:00'), '02:30')->format('Y-m-d H:i'))->toBe('2027-03-02 02:30')
        ->and($schedule->expectedAt(psDate('2027-03-01 20:00'), '22:00', 35)->format('Y-m-d H:i'))->toBe('2027-03-01 22:35');
});

/**
 * @return array{scan_status: ScanStatus, sequence_valid: bool, within_time_window: bool, gps_distance_meters: float|null}
 */
function psScan(int $order, ?int $last, string $scannedAt, ?float $lat = 45.4045, ?float $lon = 10.9981): array
{
    return (new PatrolScanEvaluator)->evaluate($order, $last, [1, 2, 3, 4], psDate($scannedAt), psDate('2027-03-01 22:10'), 10, 45.4045, 10.9981, 30, $lat, $lon);
}

test('a scan inside the tolerance window, in sequence and on the spot is on time', function (): void {
    expect(psScan(1, null, '2027-03-01 22:15'))->toMatchArray(['scan_status' => ScanStatus::ON_TIME, 'sequence_valid' => true, 'within_time_window' => true, 'gps_distance_meters' => 0.0])
        ->and(psScan(1, null, '2027-03-01 22:20')['scan_status'])->toBe(ScanStatus::ON_TIME)
        ->and(psScan(1, null, '2027-03-01 22:00')['scan_status'])->toBe(ScanStatus::ON_TIME);
});

test('a scan outside the tolerance window is early or late', function (): void {
    expect(psScan(1, null, '2027-03-01 21:59:59')['scan_status'])->toBe(ScanStatus::EARLY)
        ->and(psScan(1, null, '2027-03-01 22:20:01')['scan_status'])->toBe(ScanStatus::LATE)
        ->and(psScan(1, null, '2027-03-01 22:20:01')['within_time_window'])->toBeFalse();
});

test('a checkpoint scanned out of order, twice, or skipping one is out of sequence', function (): void {
    expect(psScan(2, null, '2027-03-01 22:10')['scan_status'])->toBe(ScanStatus::OUT_OF_SEQUENCE)
        ->and(psScan(3, 1, '2027-03-01 22:10')['sequence_valid'])->toBeFalse()
        ->and(psScan(1, 1, '2027-03-01 22:10')['scan_status'])->toBe(ScanStatus::OUT_OF_SEQUENCE)
        ->and(psScan(2, 1, '2027-03-01 22:10')['sequence_valid'])->toBeTrue()
        ->and(psScan(4, 3, '2027-03-01 22:10')['sequence_valid'])->toBeTrue();
});

test('a scan far from the checkpoint is a geofence mismatch, a missing position is not', function (): void {
    expect(psScan(1, null, '2027-03-01 22:10', 45.4100, 10.9981))->toMatchArray(['scan_status' => ScanStatus::GEOFENCE_MISMATCH])
        ->and(psScan(1, null, '2027-03-01 22:10', null, null)['scan_status'])->toBe(ScanStatus::ON_TIME)
        ->and(psScan(1, null, '2027-03-01 22:10', null, null)['gps_distance_meters'])->toBeNull();
});

// --- Billing --------------------------------------------------------------------------------------------------------------------

test('every cycle bills in its own months', function (): void {
    $calculator = new VigilanceBillingCalculator;
    $start = psDate('2026-04-15');
    $format = static fn (?array $period): ?string => $period === null ? null : $period['start']->format('Y-m-d').'/'.$period['end']->format('Y-m-d');

    expect($format($calculator->period(BillingCycle::MONTHLY, $start, 2027, 2)))->toBe('2027-02-01/2027-02-28')
        ->and($format($calculator->period(BillingCycle::QUARTERLY, $start, 2027, 3)))->toBe('2027-01-01/2027-03-31')
        ->and($format($calculator->period(BillingCycle::QUARTERLY, $start, 2027, 4)))->toBeNull()
        ->and($format($calculator->period(BillingCycle::ANNUAL, $start, 2027, 4)))->toBe('2027-04-01/2028-03-31')
        ->and($format($calculator->period(BillingCycle::ANNUAL, $start, 2027, 5)))->toBeNull();
});

test('the period that contains a day follows the cycle of the contract', function (): void {
    $calculator = new VigilanceBillingCalculator;
    $start = psDate('2026-04-15');
    $format = static fn (array $period): string => $period['start']->format('Y-m-d').'/'.$period['end']->format('Y-m-d');

    expect($format($calculator->periodContaining(BillingCycle::MONTHLY, $start, psDate('2027-02-17'))))->toBe('2027-02-01/2027-02-28')
        ->and($format($calculator->periodContaining(BillingCycle::QUARTERLY, $start, psDate('2027-05-20'))))->toBe('2027-04-01/2027-06-30')
        ->and($format($calculator->periodContaining(BillingCycle::ANNUAL, $start, psDate('2027-02-17'))))->toBe('2026-04-01/2027-03-31')
        ->and($format($calculator->periodContaining(BillingCycle::ANNUAL, $start, psDate('2027-04-02'))))->toBe('2027-04-01/2028-03-31');
});

test('the contract must be in force for a day of the period', function (): void {
    $calculator = new VigilanceBillingCalculator;

    expect($calculator->overlaps(psDate('2027-02-15'), null, psDate('2027-02-01'), psDate('2027-02-28')))->toBeTrue()
        ->and($calculator->overlaps(psDate('2027-03-01'), null, psDate('2027-02-01'), psDate('2027-02-28')))->toBeFalse()
        ->and($calculator->overlaps(psDate('2026-01-01'), psDate('2027-01-31'), psDate('2027-02-01'), psDate('2027-02-28')))->toBeFalse()
        ->and($calculator->overlaps(psDate('2026-01-01'), psDate('2027-02-01'), psDate('2027-02-01'), psDate('2027-02-28')))->toBeTrue();
});

test('the free allowance covers the first callouts and the others are extra, except the ones already billed', function (): void {
    $callouts = [
        ['id' => 'a', 'outcome' => AlarmOutcome::VERIFIED_BREAK_IN->value, 'billed' => false],
        ['id' => 'b', 'outcome' => AlarmOutcome::FALSE_ALARM_USER->value, 'billed' => false],
        ['id' => 'c', 'outcome' => AlarmOutcome::FALSE_ALARM_USER->value, 'billed' => false],
        ['id' => 'd', 'outcome' => AlarmOutcome::FALSE_ALARM_TECHNICAL->value, 'billed' => true],
        ['id' => 'e', 'outcome' => null, 'billed' => false],
    ];

    $allocation = (new VigilanceBillingCalculator)->allocate($callouts, 2);

    expect($allocation['covered'])->toBe(['a', 'b'])
        ->and($allocation['extra'])->toBe([['id' => 'c', 'false_alarm' => true], ['id' => 'e', 'false_alarm' => false]])
        ->and((new VigilanceBillingCalculator)->allocate($callouts, 10)['extra'])->toBe([])
        ->and((new VigilanceBillingCalculator)->cents('45.10'))->toBe(4510);
});
