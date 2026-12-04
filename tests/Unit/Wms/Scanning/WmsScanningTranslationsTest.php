<?php

declare(strict_types=1);

use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\WmsScanningUiFrontendTranslations;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Enums\FeedbackSignal;
use Modules\Wms\Scanning\Enums\ScannerDriver;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Enums\SyncStatus;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Workflows\TransferWorkflow;

const WMS_SCANNING_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text of the scanning screens exists and is filled in the four languages', function (): void {
    foreach (WmsScanningUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('the placeholders of a text are the same in every language', function (): void {
    foreach (WmsScanningUiFrontendTranslations::definitions() as $key => $texts) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z]+\}/', $text, $found);
            sort($found[0]);

            return $found[0];
        }, $texts);

        expect(array_unique(array_map('json_encode', $placeholders)))->toHaveCount(1, $key);
    }
});

test('every enumeration value that is shown has a label', function (): void {
    foreach (WMS_SCANNING_LOCALES as $locale) {
        $texts = WmsScanningUiFrontendTranslations::all($locale);
        $missing = [];

        foreach (ScanWorkflow::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.workflow_'.$case->value]) ? null : 'workflow '.$case->value;
        }

        foreach (FeedbackSignal::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.signal_'.$case->value]) ? null : 'signal '.$case->value;
        }

        foreach (ScannerDriver::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.driver_'.$case->value]) ? null : 'driver '.$case->value;
        }

        foreach ([WmsScannerDevice::STATUS_ACTIVE, WmsScannerDevice::STATUS_INACTIVE, WmsScannerDevice::STATUS_RETIRED] as $status) {
            $missing[] = isset($texts['WMSSCAN.V.status_'.$status]) ? null : 'device status '.$status;
        }

        foreach (SyncStatus::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.sync_'.$case->value]) ? null : 'sync status '.$case->value;
        }

        foreach (ShortReason::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.reason_'.$case->value]) ? null : 'short reason '.$case->value;
        }

        foreach (ContainerType::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.container_'.$case->value]) ? null : 'container '.$case->value;
        }

        foreach (['retry', 'accept', 'discard', 'auto'] as $action) {
            $missing[] = isset($texts['WMSSCAN.V.action_'.$action]) ? null : 'conflict action '.$action;
        }

        foreach (ConflictPolicy::cases() as $case) {
            $missing[] = isset($texts['WMSSCAN.V.policy_'.$case->value], $texts['WMSSCAN.V.policy_hint_'.$case->value]) ? null : 'conflict policy '.$case->value;
        }

        foreach (TransferWorkflow::LEGS as $leg) {
            $missing[] = isset($texts['WMSSCAN.V.leg_'.$leg]) ? null : 'transfer leg '.$leg;
        }

        expect(array_values(array_filter($missing)))->toBe([], "Enum labels missing in {$locale}");
    }
});

test('every code of the feedback messages of the API has a label for the logs', function (): void {
    $texts = WmsScanningUiFrontendTranslations::all('en');
    $codes = array_keys((array) (require base_path('lang/en/wms_scanning.php'))['feedback']);
    $success = [
        'bin_verified', 'container_ok', 'container_opened', 'count_bin_ok', 'counted', 'decoded', 'destination_ok', 'document_ok', 'item_ok',
        'item_verified', 'line_complete', 'location_ok', 'packed', 'pick_done', 'processed', 'putaway_done', 'received', 'resolved', 'sealed',
        'source_ok', 'weight_ok', 'count_item_ok',
        'transfer_order_ok', 'transfer_source_ok', 'transfer_item_ok', 'transfer_moved', 'transfer_shipped', 'transfer_received', 'transfer_received_partial',
    ];

    $missing = array_values(array_filter(
        array_diff($codes, $success),
        static fn (string $code): bool => ! isset($texts['WMSSCAN.ERR.'.$code]),
    ));

    expect($missing)->toBe([]);
});

test('the keys of the scanning screens never overlap the ones of the global dictionary', function (): void {
    expect(array_intersect_key(WmsScanningUiFrontendTranslations::all('it'), ItalianFrontendTranslations::all()))->toBe([]);
});

test('an unsupported locale is refused', function (): void {
    expect(fn () => WmsScanningUiFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});
