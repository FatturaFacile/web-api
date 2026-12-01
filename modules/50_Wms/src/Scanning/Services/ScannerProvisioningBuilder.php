<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Modules\Wms\Scanning\Enums\ScannerDriver;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Models\WmsScannerProfile;

/**
 * Builds the provisioning payload a terminal loads to configure itself: the Zebra DataWedge profile (SET_CONFIG intent), the
 * Honeywell Data Collection claim, the Datalogic DecodeWedge settings, the UHF RFID reader settings, the camera settings of a
 * phone or the keyboard wedge settings of a browser terminal. Values of the profile override the defaults of the driver.
 */
final class ScannerProvisioningBuilder
{
    /** Canonical symbology names and the DataWedge decoder parameter that enables each. */
    public const array DATAWEDGE_DECODERS = [
        'ean13' => 'decoder_ean13', 'ean8' => 'decoder_ean8', 'upca' => 'decoder_upca', 'upce' => 'decoder_upce0',
        'code128' => 'decoder_code128', 'gs1_128' => 'decoder_code128', 'code39' => 'decoder_code39', 'code93' => 'decoder_code93',
        'itf14' => 'decoder_i2of5', 'gs1_databar' => 'decoder_gs1_databar', 'datamatrix' => 'decoder_datamatrix', 'gs1_datamatrix' => 'decoder_datamatrix',
        'qr' => 'decoder_qrcode', 'pdf417' => 'decoder_pdf417', 'aztec' => 'decoder_aztec',
    ];

    public const array DEFAULT_SYMBOLOGIES = ['ean13', 'ean8', 'upca', 'code128', 'gs1_128', 'itf14', 'datamatrix', 'gs1_datamatrix', 'qr'];

    /**
     * @return array<string, mixed>
     */
    public function build(WmsScannerDevice $device, ?WmsScannerProfile $profile = null): array
    {
        $driver = ScannerDriver::tryFrom($device->vendor_driver) ?? ScannerDriver::KeyboardWedge;
        $config = array_replace_recursive($this->defaults($driver), $profile->config ?? []);
        $symbologies = $profile->symbologies ?? self::DEFAULT_SYMBOLOGIES;
        $feedback = array_replace_recursive($this->defaultFeedback(), $profile->feedback_rules ?? []);
        $name = 'FFWMS_'.strtoupper(preg_replace('/[^A-Za-z0-9]+/', '_', $profile->code ?? $device->device_uid) ?? 'DEVICE');

        [$format, $payload] = match ($driver) {
            ScannerDriver::ZebraDatawedge => ['datawedge_set_config', $this->datawedge($name, $config, $symbologies, $feedback)],
            ScannerDriver::HoneywellMobility => ['honeywell_claim_scanner', $this->honeywell($name, $config, $symbologies, $feedback)],
            ScannerDriver::DatalogicSdk => ['datalogic_decodewedge', $this->datalogic($name, $config, $symbologies, $feedback)],
            ScannerDriver::UhfRfidReader => ['uhf_rfid_settings', ['reader' => $config, 'feedback' => $feedback]],
            ScannerDriver::MobileCamera => ['camera_settings', ['camera' => $config, 'symbologies' => $symbologies, 'feedback' => $feedback]],
            ScannerDriver::KeyboardWedge => ['keyboard_wedge', ['wedge' => array_replace($config, $profile->wedge ?? []), 'feedback' => $feedback]],
        };

        $encoded = json_encode($payload, JSON_THROW_ON_ERROR);

        return [
            'driver' => $driver->value,
            'format' => $format,
            'profile_name' => $name,
            'filename' => strtolower($name).'.json',
            'device_uid' => $device->device_uid,
            'payload' => $payload,
            'checksum' => hash('sha256', $encoded),
            'generated_at' => now()->toIso8601String(),
        ];
    }

    /**
     * The defaults of each driver; a profile overrides them key by key.
     *
     * @return array<string, mixed>
     */
    public function defaults(ScannerDriver $driver): array
    {
        $intent = ['action' => (string) config('wms_scanning.intent.action'), 'category' => (string) config('wms_scanning.intent.category')];

        return match ($driver) {
            ScannerDriver::ZebraDatawedge => $intent + ['intent_delivery' => 2, 'scanner_selection' => 'auto', 'data_extra' => 'com.symbol.datawedge.data_string', 'label_type_extra' => 'com.symbol.datawedge.label_type', 'keystroke_output' => false],
            ScannerDriver::HoneywellMobility => $intent + ['scanner' => 'dcs.scanner.imager', 'data_extra' => 'data', 'code_id_extra' => 'codeId', 'aim_id_extra' => 'aimId', 'trigger_mode' => 'auto_control'],
            ScannerDriver::DatalogicSdk => $intent + ['data_extra' => 'com.datalogic.decode.intentwedge.barcode_string', 'type_extra' => 'com.datalogic.decode.intentwedge.barcode_type', 'enable_decodewedge' => true],
            ScannerDriver::UhfRfidReader => ['antenna_power_dbm' => 27, 'session' => 'S1', 'rssi_threshold_dbm' => -70, 'dedup_window_ms' => 1500, 'q_value' => 4, 'report_mode' => 'bulk', 'tag_filter' => ['sgtin-96', 'sscc-96']],
            ScannerDriver::MobileCamera => ['facing' => 'back', 'torch' => false, 'autofocus' => true, 'resolution' => '1280x720', 'scan_interval_ms' => 250, 'continuous' => true],
            ScannerDriver::KeyboardWedge => ['prefix' => '', 'suffix' => 'Enter', 'inter_char_ms' => 35, 'min_length' => 4],
        };
    }

    /**
     * Default beep, vibration and LED rules per signal.
     *
     * @return array<string, array<string, mixed>>
     */
    public function defaultFeedback(): array
    {
        return [
            'success' => ['beep' => 'chime_high', 'vibrate_ms' => [80], 'led' => 'green', 'duration_ms' => 150],
            'warning' => ['beep' => 'beep_double', 'vibrate_ms' => [150, 80, 150], 'led' => 'amber', 'duration_ms' => 400],
            'error' => ['beep' => 'buzz_low', 'vibrate_ms' => [400, 120, 400, 120, 400], 'led' => 'red', 'duration_ms' => 900],
        ];
    }

    /**
     * Zebra DataWedge: the SET_CONFIG extra that creates the profile bound to the app, with barcode decoders, intent output
     * (broadcast) and feedback, and the keystroke output off.
     *
     * @param  array<string, mixed>  $config
     * @param  list<string>  $symbologies
     * @param  array<string, array<string, mixed>>  $feedback
     * @return array<string, mixed>
     */
    private function datawedge(string $name, array $config, array $symbologies, array $feedback): array
    {
        $decoders = [];

        foreach (self::DATAWEDGE_DECODERS as $symbology => $parameter) {
            $decoders[$parameter] = in_array($symbology, $symbologies, true) || ($decoders[$parameter] ?? 'false') === 'true' ? 'true' : 'false';
        }

        return [
            'action' => 'com.symbol.datawedge.api.ACTION',
            'extras' => [
                'com.symbol.datawedge.api.SET_CONFIG' => [
                    'PROFILE_NAME' => $name,
                    'PROFILE_ENABLED' => 'true',
                    'CONFIG_MODE' => 'CREATE_IF_NOT_EXIST',
                    'APP_LIST' => [['PACKAGE_NAME' => (string) config('wms_scanning.application_package'), 'ACTIVITY_LIST' => ['*']]],
                    'PLUGIN_CONFIG' => [
                        ['PLUGIN_NAME' => 'BARCODE', 'RESET_CONFIG' => 'true', 'PARAM_LIST' => $decoders + [
                            'scanner_selection' => (string) $config['scanner_selection'],
                            'decode_haptic_feedback' => ($feedback['success']['vibrate_ms'] ?? []) !== [] ? 'true' : 'false',
                            'decode_audio_feedback_uri' => '',
                        ]],
                        ['PLUGIN_NAME' => 'INTENT', 'RESET_CONFIG' => 'true', 'PARAM_LIST' => [
                            'intent_output_enabled' => 'true',
                            'intent_action' => (string) $config['action'],
                            'intent_category' => (string) $config['category'],
                            'intent_delivery' => (string) $config['intent_delivery'],
                        ]],
                        ['PLUGIN_NAME' => 'KEYSTROKE', 'PARAM_LIST' => ['keystroke_output_enabled' => $config['keystroke_output'] ? 'true' : 'false']],
                    ],
                ],
            ],
            'receiver' => ['action' => (string) $config['action'], 'data_extra' => (string) $config['data_extra'], 'label_type_extra' => (string) $config['label_type_extra']],
        ];
    }

    /**
     * Honeywell Data Collection: the claim of the scanner with the intent properties for the app.
     *
     * @param  array<string, mixed>  $config
     * @param  list<string>  $symbologies
     * @param  array<string, array<string, mixed>>  $feedback
     * @return array<string, mixed>
     */
    private function honeywell(string $name, array $config, array $symbologies, array $feedback): array
    {
        return [
            'action' => 'com.honeywell.aidc.action.ACTION_CLAIM_SCANNER',
            'extras' => [
                'com.honeywell.aidc.extra.EXTRA_SCANNER' => (string) $config['scanner'],
                'com.honeywell.aidc.extra.EXTRA_PROFILE' => $name,
                'com.honeywell.aidc.extra.EXTRA_PROPERTIES' => [
                    'DPR_DATA_INTENT' => true,
                    'DPR_DATA_INTENT_ACTION' => (string) $config['action'],
                    'TRIG_AUTO_MODE_TIMEOUT' => 0,
                    'TRIG_CONTROL_MODE' => (string) $config['trigger_mode'],
                    'DEC_EAN13_ENABLED' => in_array('ean13', $symbologies, true),
                    'DEC_EAN8_ENABLED' => in_array('ean8', $symbologies, true),
                    'DEC_UPCA_ENABLE' => in_array('upca', $symbologies, true),
                    'DEC_CODE128_ENABLED' => in_array('code128', $symbologies, true) || in_array('gs1_128', $symbologies, true),
                    'DEC_CODE39_ENABLED' => in_array('code39', $symbologies, true),
                    'DEC_DATAMATRIX_ENABLED' => in_array('datamatrix', $symbologies, true) || in_array('gs1_datamatrix', $symbologies, true),
                    'DEC_QR_ENABLED' => in_array('qr', $symbologies, true),
                    'DEC_PDF417_ENABLED' => in_array('pdf417', $symbologies, true),
                    'DEC_GS1_128_ENABLED' => in_array('gs1_128', $symbologies, true),
                    'DEC_GS1_DATABAR_ENABLED' => in_array('gs1_databar', $symbologies, true),
                    'NOTIFY_GOOD_READ_ENABLED' => ($feedback['success']['beep'] ?? '') !== '',
                    'NOTIFY_BAD_READ_ENABLED' => ($feedback['error']['beep'] ?? '') !== '',
                ],
            ],
            'receiver' => ['action' => (string) $config['action'], 'data_extra' => (string) $config['data_extra'], 'code_id_extra' => (string) $config['code_id_extra'], 'aim_id_extra' => (string) $config['aim_id_extra']],
        ];
    }

    /**
     * Datalogic DecodeWedge: intent output of the decoded string and the enabled symbologies.
     *
     * @param  array<string, mixed>  $config
     * @param  list<string>  $symbologies
     * @param  array<string, array<string, mixed>>  $feedback
     * @return array<string, mixed>
     */
    private function datalogic(string $name, array $config, array $symbologies, array $feedback): array
    {
        return [
            'profile' => $name,
            'decodewedge' => [
                'enabled' => (bool) $config['enable_decodewedge'],
                'output' => 'intent',
                'intent_action' => (string) $config['action'],
                'intent_category' => (string) $config['category'],
                'data_extra' => (string) $config['data_extra'],
                'type_extra' => (string) $config['type_extra'],
            ],
            'symbologies' => $symbologies,
            'good_read_feedback' => ['sound' => ($feedback['success']['beep'] ?? '') !== '', 'vibrate' => ($feedback['success']['vibrate_ms'] ?? []) !== [], 'led' => (string) ($feedback['success']['led'] ?? 'green')],
            'bad_read_feedback' => ['sound' => ($feedback['error']['beep'] ?? '') !== '', 'vibrate' => ($feedback['error']['vibrate_ms'] ?? []) !== [], 'led' => (string) ($feedback['error']['led'] ?? 'red')],
        ];
    }
}
