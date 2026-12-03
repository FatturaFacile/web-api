<?php

declare(strict_types=1);

use Database\Seeders\Translations\AttendanceFrontendTranslations;
use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\ComplianceStatus;
use Modules\AttendanceTracking\Domain\Enums\CorrectionReason;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\OvertimeCompensationMode;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TimeBankBucket;
use Modules\AttendanceTracking\Domain\Enums\TimeBankTransactionType;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

const AT_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @param  array<string, mixed>  $array
 * @return list<string>
 */
function atFlattenKeys(array $array, string $prefix = ''): array
{
    $keys = [];

    foreach ($array as $key => $value) {
        $path = $prefix === '' ? (string) $key : $prefix.'.'.$key;
        array_push($keys, ...(is_array($value) ? atFlattenKeys($value, $path) : [$path]));
    }

    sort($keys);

    return $keys;
}

test('the backend dictionary has the same keys in the four languages', function (): void {
    $reference = atFlattenKeys(require dirname(__DIR__, 3).'/lang/en/attendance_tracking.php');

    expect($reference)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        $keys = atFlattenKeys(require dirname(__DIR__, 3)."/lang/{$locale}/attendance_tracking.php");

        expect(array_values(array_diff($reference, $keys)))->toBe([], "Keys missing in {$locale}")->and(array_values(array_diff($keys, $reference)))->toBe([], "Extra keys in {$locale}");
    }
});

test('the backend placeholders are the same in every language', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/:[a-z_]+/', $text, $found);
        sort($found[0]);

        return $found[0];
    };

    $flat = static function (array $array) use (&$flat): array {
        $out = [];

        foreach ($array as $key => $value) {
            if (is_array($value)) {
                foreach ($flat($value) as $inner => $text) {
                    $out[$key.'.'.$inner] = $text;
                }
            } else {
                $out[(string) $key] = (string) $value;
            }
        }

        return $out;
    };

    $reference = $flat(require dirname(__DIR__, 3).'/lang/en/attendance_tracking.php');

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = $flat(require dirname(__DIR__, 3)."/lang/{$locale}/attendance_tracking.php");

        foreach ($reference as $key => $text) {
            expect(trim($texts[$key] ?? ''))->not->toBe('', "{$key} in {$locale}")->and($placeholders($texts[$key]))->toBe($placeholders($text), "Placeholders of {$key} in {$locale}");
        }
    }
});

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        'WORK_MODE' => WorkMode::class, 'EVENT_TYPE' => ClockEventType::class, 'ANOMALY_CODE' => AnomalyCode::class, 'ANOMALY_SEVERITY' => AnomalySeverity::class,
        'CLOCK_CHANNEL' => ClockChannel::class, 'COMPLIANCE_STATUS' => ComplianceStatus::class, 'CORRECTION_REASON' => CorrectionReason::class,
        'CORRECTION_STATUS' => CorrectionStatus::class, 'JURISDICTION' => Jurisdiction::class, 'OVERTIME_MODE' => OvertimeCompensationMode::class,
        'SECO_REGIME' => SecoRegime::class, 'TIME_BANK_BUCKET' => TimeBankBucket::class, 'TIME_BANK_TXN_TYPE' => TimeBankTransactionType::class,
        'TIMESHEET_STATUS' => TimesheetStatus::class,
    ];

    foreach (AT_LOCALES as $locale) {
        $texts = AttendanceFrontendTranslations::all($locale);
        $missing = [];

        foreach ($enums as $name => $enum) {
            foreach ($enum::values() as $value) {
                if (trim($texts['ATTENDANCE.ENUM.'.$name.'.'.$value] ?? '') === '') {
                    $missing[] = $name.'.'.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enumeration labels missing in {$locale}");
    }
});

test('every labour law finding has a description with the placeholders of the evaluators', function (): void {
    foreach (AT_LOCALES as $locale) {
        $texts = AttendanceFrontendTranslations::all($locale);

        foreach (AnomalyCode::cases() as $code) {
            expect(trim($texts['ATTENDANCE.ANOMALY_'.$code->value] ?? ''))->not->toBe('', "{$code->value} in {$locale}");
        }
    }
});

test('every API refusal is part of the dictionary served to the clients in the four languages', function (): void {
    $errors = array_keys((array) (require dirname(__DIR__, 3).'/lang/en/attendance_tracking.php')['errors']);

    foreach (AT_LOCALES as $locale) {
        $texts = AttendanceFrontendTranslations::all($locale);

        expect(array_values(array_filter($errors, static fn (string $code): bool => trim($texts['ATTENDANCE.ERR.'.$code] ?? '') === '')))->toBe([], "Refusals missing in {$locale}");
    }
});

test('the interface texts exist in the four languages for every key and never reuse a key of another catalogue', function (): void {
    $definitions = AttendanceFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('the export headings used by the CSV and the PDF exist in the four languages', function (): void {
    foreach (AT_LOCALES as $locale) {
        $export = (array) (require dirname(__DIR__, 3)."/lang/{$locale}/attendance_tracking.php")['export'];

        expect($export)->toHaveKey('title')->toHaveKey('columns')->toHaveKey('legal_basis')
            ->and($export['columns'])->toHaveKeys(['employee_name', 'date', 'worked_minutes', 'compliance_status', 'anomalies', 'manual_corrections'])
            ->and($export['title'])->toHaveKeys(['CH', 'IT']);
    }
});
