<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests\Concerns;

use Illuminate\Validation\Rule;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;

/**
 * The fields of a fiscal device. The rules that depend on the country (matricola, UID-MWST, driver of the country) are checked by the device service.
 */
trait FiscalDeviceRules
{
    use ScopesFiscalRules;

    /**
     * @return array<string, mixed>
     */
    protected function deviceRules(string $presence): array
    {
        return [
            'name' => [$presence, 'string', 'max:120'],
            'country_code' => [$presence, 'string', Rule::in(['IT', 'CH'])],
            'driver_protocol' => [$presence, 'string', Rule::in(DriverProtocol::values())],
            'store_warehouse_id' => ['nullable', 'uuid', $this->existsInTenant('warehouses')],
            'pos_terminal_id' => ['nullable', 'uuid', $this->existsInTenant('pos_terminals')],
            'matricola_rt' => ['nullable', 'string', 'max:20', 'regex:/^[A-Za-z0-9]+$/'],
            'ip_address_or_serial_port' => ['nullable', 'string', 'max:120'],
            'port' => ['nullable', 'integer', 'between:1,65535'],
            'timeout_ms' => ['nullable', 'integer', 'between:500,60000'],
            'uid_mwst' => ['nullable', 'string', 'max:30'],
            'vat_department_mapping' => ['nullable', 'array'],
            'vat_department_mapping.*' => ['integer', 'between:1,99'],
            'payment_terminal_config' => ['nullable', 'array'],
            'payment_terminal_config.provider' => ['nullable', 'string', Rule::in(TerminalProvider::values())],
            'payment_terminal_config.terminal_id' => ['nullable', 'string', 'max:60'],
            'payment_terminal_config.host' => ['nullable', 'string', 'max:120'],
            'payment_terminal_config.port' => ['nullable', 'integer', 'between:1,65535'],
            'payment_terminal_config.merchant_id' => ['nullable', 'string', 'max:60'],
            'payment_terminal_config.reader_id' => ['nullable', 'string', 'max:60'],
            'driver_config' => ['nullable', 'array'],
            'driver_config.ade_base_url' => ['nullable', 'url:https', 'max:255'],
            'driver_config.ade_client_id' => ['nullable', 'string', 'max:255'],
            'driver_config.ade_client_secret' => ['nullable', 'string', 'max:255'],
            'driver_config.webhook_secret' => ['nullable', 'string', 'min:16', 'max:255'],
            'driver_config.terminal_api_key' => ['nullable', 'string', 'max:255'],
        ];
    }
}
