<?php

declare(strict_types=1);

use Modules\Wms\Scanning\Enums\FeedbackSignal;
use Modules\Wms\Scanning\Enums\ScannerDriver;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * @return array<string, array<string, string>>
 */
function scanningLang(string $locale): array
{
    return require base_path("lang/{$locale}/wms_scanning.php");
}

test('the four languages have the same keys', function (): void {
    $english = scanningLang('en');

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = scanningLang($locale);

        foreach ($english as $group => $entries) {
            expect(array_keys($texts[$group]))->toEqualCanonicalizing(array_keys($entries), "{$locale} {$group}");
        }
    }
});

test('a text uses the same placeholders in every language', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/:[a-z]+/', $text, $found);
        sort($found[0]);

        return $found[0];
    };

    foreach (scanningLang('en')['feedback'] as $key => $english) {
        foreach (['it', 'de', 'fr'] as $locale) {
            $translated = scanningLang($locale)['feedback'][$key];

            // Ordinary words after a colon ("Check: ...") are not placeholders, so compare only the ones the English text declares.
            foreach ($placeholders($english) as $name) {
                expect(str_contains($translated, $name))->toBeTrue("{$locale} feedback.{$key} lacks {$name}");
            }
        }
    }
});

test('no text is empty', function (): void {
    foreach (['en', 'it', 'de', 'fr'] as $locale) {
        foreach (scanningLang($locale) as $group => $entries) {
            foreach ($entries as $key => $text) {
                expect(trim($text))->not->toBe('', "{$locale} {$group}.{$key}");
            }
        }
    }
});

test('a feedback directive carries the colour, the vibration, the tone and the next scan', function (): void {
    app()->setLocale('en');
    $error = ScanFeedback::error('wrong_bin', 'bin', ['code' => 'A-01'], ['expected' => 'A-02'])->toArray();
    $success = ScanFeedback::success('bin_verified', 'item', ['code' => 'A-01'])->toArray();
    $warning = ScanFeedback::warning('near_expiry')->toArray();

    expect($error)->toMatchArray([
        'feedback_signal' => 'error',
        'audio_cue' => 'buzz_low',
        'error_code' => 'wrong_bin',
        'message' => 'Wrong location A-01.',
        'next_expected_scan' => 'bin',
    ])
        ->and($error['haptic_pattern'])->toBe([400, 120, 400, 120, 400])
        ->and($success['error_code'])->toBeNull()
        ->and($success['audio_cue'])->toBe('chime_high')
        ->and($success['haptic_pattern'])->toBe([80])
        ->and($warning['feedback_signal'])->toBe('warning')
        ->and($warning['audio_cue'])->toBe('beep_double');
});

test('every feedback code used by the flows has a text', function (): void {
    $codes = [];

    foreach (glob(base_path('modules/50_Wms/src/Scanning/{Workflows,Services}/*.php'), GLOB_BRACE) ?: [] as $file) {
        preg_match_all("/(?:because|Feedback::(?:success|warning|error))\\('([a-z_]+)'/", (string) file_get_contents($file), $found);
        array_push($codes, ...$found[1]);
        preg_match_all("/passed\\('([a-z_]+)'/", (string) file_get_contents($file), $passed);
        array_push($codes, ...$passed[1]);
    }

    $texts = scanningLang('en')['feedback'];
    $missing = array_values(array_diff(array_unique($codes), array_keys($texts)));

    expect($codes)->not->toBe([])->and($missing)->toBe([]);
});

test('a refused scan carries its feedback', function (): void {
    app()->setLocale('en');
    $violation = ScanRuleViolation::because('expired', ['date' => '2020-01-01'], [], 'item');

    expect($violation->feedback->isError())->toBeTrue()
        ->and($violation->getMessage())->toBe('Expired on 2020-01-01: do not use.')
        ->and($violation->feedback->nextExpectedScan)->toBe('item');
});

test('the enumerations list their values', function (): void {
    expect(ScannerDriver::values())->toBe(['zebra_datawedge', 'honeywell_mobility', 'datalogic_sdk', 'uhf_rfid_reader', 'mobile_camera', 'keyboard_wedge'])
        ->and(ScanWorkflow::guided())->toBe(['receiving', 'putaway', 'picking', 'packing', 'inventory_count', 'transfer'])
        ->and(ScannerDriver::UhfRfidReader->isRfid())->toBeTrue()
        ->and(FeedbackSignal::Warning->hapticPattern())->toBe([150, 80, 150]);
});
