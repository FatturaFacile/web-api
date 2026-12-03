<?php

declare(strict_types=1);

use Database\Seeders\Translations\IndustrialIotFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\IndustrialIot\Domain\Enums\DispatchStatus;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Enums\OperatorReasonCode;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Enums\StopCategory;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;

const IOT_LOCALES = ['it', 'de', 'fr', 'en'];

/**
 * @return array<string, mixed>
 */
function iotLang(string $locale): array
{
    return Arr::dot(require dirname(__DIR__, 3).'/lang/'.$locale.'/industrial_iot.php');
}

test('the backend dictionary has the same keys in the four locales and no empty text', function (): void {
    $reference = array_keys(iotLang('en'));

    foreach (IOT_LOCALES as $locale) {
        $lang = iotLang($locale);

        expect(array_keys($lang))->toEqualCanonicalizing($reference);

        foreach ($lang as $key => $text) {
            expect(trim((string) $text))->not->toBe('', "{$locale}.{$key} is empty");
        }
    }
});

test('every compliance summary key the strategies report has a label in the printable report', function (): void {
    $summary = array_keys(iotLang('en'));
    $keys = [
        'interconnection_pairs_count', 'baseline_kwh_per_unit', 'current_kwh_per_unit', 'energy_reduction_pct', 'tax_credit_bracket_pct', 'total_kwh', 'downlink_count', 'uplink_count',
        'kwh_per_unit', 'kwh_per_shift_avg', 'target_kwh_per_unit', 'target_attained', 'iec62443_gateways_total', 'iec62443_gateways_encrypted', 'command_audit_entries',
    ];

    foreach ($keys as $key) {
        expect($summary)->toContain('reports.summary.'.$key);
    }

    foreach (['legal_basis', 'interconnection_proof', 'energy_baseline', 'gateways', 'energy_efficiency', 'iec62443_gateways', 'command_audit'] as $section) {
        expect($summary)->toContain('reports.sections.'.$section);
    }
});

test('the frontend dictionary has four texts per key and a translation for every code the API reports', function (): void {
    $definitions = IndustrialIotFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', "{$key} has an empty text");
        }
    }

    $it = IndustrialIotFrontendTranslations::all('it');
    $en = IndustrialIotFrontendTranslations::all('en');
    expect(array_keys($it))->toBe(array_keys($en))->and(array_keys(IndustrialIotFrontendTranslations::all('de')))->toBe(array_keys($en))->and(array_keys(IndustrialIotFrontendTranslations::all('fr')))->toBe(array_keys($en));

    $codes = [
        'protocol' => ProtocolType::values(), 'status' => [...MachineStatus::values(), 'OFFLINE'], 'stopCategory' => StopCategory::values(), 'dispatchStatus' => DispatchStatus::values(),
        'heartbeat' => HeartbeatStatus::values(), 'reason' => OperatorReasonCode::values(),
    ];

    foreach ($codes as $group => $values) {
        $present = array_filter(array_keys($en), static fn (string $key): bool => str_starts_with($key, 'iot.enum.'.$group.'.') || str_starts_with($key, 'iot.'.$group.'.'));

        foreach ($values as $value) {
            expect(array_filter($present, static fn (string $key): bool => str_ends_with($key, '.'.$value)))->not->toBeEmpty("no translation for {$group} {$value}");
        }
    }

    foreach (NodeMappingValidator::KEYS as $key) {
        expect($en)->toHaveKey('iot.mapping.'.$key);
    }
});

test('the codes of the API errors are translated for the client', function (): void {
    $en = IndustrialIotFrontendTranslations::all('en');

    foreach (['gateway_not_found', 'stop_event_not_found', 'work_order_not_found', 'gateway_inactive', 'work_order_not_open', 'work_order_phase_mismatch', 'dispatch_not_found', 'dispatch_already_closed'] as $code) {
        expect($en)->toHaveKey('iot.error.'.$code);
    }

    foreach (['endpoint_invalid', 'endpoint_not_encrypted', 'auth_not_configured', 'node_mapping_invalid', 'no_recent_heartbeat'] as $code) {
        expect($en)->toHaveKey('iot.issue.'.$code);
    }

    foreach (['required', 'invalid_format', 'unknown_key', 'duplicate'] as $code) {
        expect($en)->toHaveKey('iot.mappingError.'.$code);
    }

    foreach ([
        'interconnection_pairs_count', 'baseline_kwh_per_unit', 'current_kwh_per_unit', 'energy_reduction_pct', 'tax_credit_bracket_pct', 'total_kwh', 'downlink_count', 'uplink_count',
        'kwh_per_unit', 'kwh_per_shift_avg', 'target_kwh_per_unit', 'target_attained', 'iec62443_gateways_total', 'iec62443_gateways_encrypted', 'command_audit_entries',
    ] as $key) {
        expect($en)->toHaveKey('iot.compliance.summary.'.$key);
    }
});
