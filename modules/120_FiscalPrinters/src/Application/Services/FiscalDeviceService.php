<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\ItalianVatDepartments;
use Modules\FiscalPrinters\Domain\Services\SwissUidMwst;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * Creates, changes and removes fiscal devices. A device belongs to one country and speaks a driver of that country; an Italian hardware RT carries the
 * serial number (matricola) and its VAT department mapping, a Swiss one the UID-MWST (checked, with its check digit) and no matricola. The driver
 * credentials are kept apart, encrypted, and are never returned.
 */
final readonly class FiscalDeviceService
{
    private const array DriverSettings = ['ade_base_url', 'ade_client_id', 'ade_client_secret', 'webhook_secret', 'terminal_api_key'];

    private const array TerminalSettings = ['terminal_id', 'host', 'port', 'merchant_id', 'reader_id'];

    public function __construct(private OpenDayLedger $day, private FiscalDeviceGateway $gateway) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws FiscalComplianceException
     */
    public function create(array $data): FiscalPrinterDevice
    {
        return FiscalPrinterDevice::query()->create([...$this->attributes($data, null), 'status' => DeviceStatus::Offline]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws FiscalComplianceException
     */
    public function update(FiscalPrinterDevice $device, array $data): FiscalPrinterDevice
    {
        $device->fill($this->attributes($data, $device))->save();

        return $device->refresh();
    }

    /**
     * @throws FiscalComplianceException
     */
    public function delete(FiscalPrinterDevice $device): void
    {
        if ($this->day->openEmissions($device)->isNotEmpty()) {
            throw FiscalComplianceException::invalid('device', 'device_has_open_day');
        }

        $device->delete();
    }

    /**
     * @return array{reachable: bool, latency_ms: int|null, transport: string, message: string}
     */
    public function testConnection(FiscalPrinterDevice $device): array
    {
        $result = $this->gateway->ping($device);

        $device->forceFill([
            'status' => $result['reachable'] ? ($device->status === DeviceStatus::Offline ? DeviceStatus::Online : $device->status) : DeviceStatus::Offline,
            'last_ping_at' => $result['reachable'] ? now() : $device->last_ping_at,
        ])->save();

        return $result;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     *
     * @throws FiscalComplianceException
     */
    private function attributes(array $data, ?FiscalPrinterDevice $current): array
    {
        $country = strtoupper((string) ($data['country_code'] ?? $current?->country_code));
        $driver = DriverProtocol::from((string) ($data['driver_protocol'] ?? $current?->driver_protocol->value));

        if (! $driver->supportsCountry($country)) {
            throw FiscalComplianceException::invalid('driver_protocol', 'driver_country_mismatch', ['driver' => $driver->value, 'country' => $country]);
        }

        $attributes = [
            'name' => (string) ($data['name'] ?? $current?->name),
            'country_code' => $country,
            'driver_protocol' => $driver,
            'store_warehouse_id' => array_key_exists('store_warehouse_id', $data) ? $data['store_warehouse_id'] : $current?->store_warehouse_id,
            'pos_terminal_id' => array_key_exists('pos_terminal_id', $data) ? $data['pos_terminal_id'] : $current?->pos_terminal_id,
            'ip_address_or_serial_port' => array_key_exists('ip_address_or_serial_port', $data) ? $data['ip_address_or_serial_port'] : $current?->ip_address_or_serial_port,
            'port' => array_key_exists('port', $data) ? $data['port'] : $current?->port,
            'timeout_ms' => (int) ($data['timeout_ms'] ?? ($current === null ? 5000 : $current->timeout_ms)),
            'matricola_rt' => null,
            'uid_mwst' => null,
            'vat_department_mapping_json' => null,
        ];

        if ($country === 'IT') {
            $matricola = strtoupper(trim((string) ($data['matricola_rt'] ?? $current?->matricola_rt)));

            if ($matricola === '' && ! $driver->isCloud()) {
                throw FiscalComplianceException::invalid('matricola_rt', 'matricola_required');
            }

            $attributes['matricola_rt'] = $matricola === '' ? null : $matricola;
            $attributes['vat_department_mapping_json'] = ItalianVatDepartments::mapping($data['vat_department_mapping'] ?? $current?->vat_department_mapping_json);
        } else {
            $uid = trim((string) ($data['uid_mwst'] ?? $current?->uid_mwst));
            $attributes['uid_mwst'] = SwissUidMwst::normalize($uid) ?? throw FiscalComplianceException::invalid('uid_mwst', $uid === '' ? 'uid_mwst_missing' : 'uid_mwst_invalid');
        }

        $attributes['payment_terminal_config_json'] = array_key_exists('payment_terminal_config', $data)
            ? $this->terminalConfig($data['payment_terminal_config'])
            : $current?->payment_terminal_config_json;

        $driverConfig = $this->driverConfig($data['driver_config'] ?? null, $current === null ? [] : ($current->driver_config_encrypted ?? []));

        if ($current === null || $driverConfig !== ($current->driver_config_encrypted ?? [])) {
            $attributes['driver_config_encrypted'] = $driverConfig === [] ? null : $driverConfig;
        }

        return $attributes;
    }

    /**
     * @return array<string, mixed>|null
     *
     * @throws FiscalComplianceException
     */
    private function terminalConfig(mixed $config): ?array
    {
        if (! is_array($config) || ($config['provider'] ?? '') === '') {
            return null;
        }

        $provider = TerminalProvider::tryFrom((string) $config['provider'])
            ?? throw FiscalComplianceException::invalid('payment_terminal_config.provider', 'terminal_provider_unsupported', ['provider' => (string) $config['provider']]);

        $clean = ['provider' => $provider->value];

        foreach (self::TerminalSettings as $key) {
            if (isset($config[$key]) && $config[$key] !== '') {
                $clean[$key] = $key === 'port' ? (int) $config[$key] : (string) $config[$key];
            }
        }

        return $clean;
    }

    /**
     * A key that is sent replaces the stored value, an empty one removes it, a key that is not sent is kept.
     *
     * @param  array<string, mixed>  $existing
     * @return array<string, mixed>
     */
    private function driverConfig(mixed $incoming, array $existing): array
    {
        $config = $existing;

        foreach (is_array($incoming) ? $incoming : [] as $key => $value) {
            if (! in_array($key, self::DriverSettings, true)) {
                continue;
            }

            if ($value === null || $value === '') {
                unset($config[$key]);
            } else {
                $config[$key] = (string) $value;
            }
        }

        return $config;
    }
}
