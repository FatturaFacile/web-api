<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Models;

use App\Models\PosTerminal;
use App\Models\Warehouse;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;

/**
 * A fiscal printer / Registratore Telematico, the AdE cloud commercial document channel or a Swiss ESC/POS receipt printer, bound to a store and
 * optionally to a POS terminal. The credentials of the driver are encrypted at rest and never serialised.
 *
 * @property string $name
 * @property string $country_code
 * @property DriverProtocol $driver_protocol
 * @property string|null $store_warehouse_id
 * @property string|null $pos_terminal_id
 * @property string|null $matricola_rt
 * @property string|null $ip_address_or_serial_port
 * @property int|null $port
 * @property int $timeout_ms
 * @property string|null $uid_mwst
 * @property array<string, int|string>|null $vat_department_mapping_json
 * @property array<string, mixed>|null $payment_terminal_config_json
 * @property array<string, mixed>|null $driver_config_encrypted
 * @property DeviceStatus $status
 * @property CarbonInterface|null $last_ping_at
 * @property CarbonInterface|null $last_z_closure_at
 */
final class FiscalPrinterDevice extends BaseEnterpriseModel
{
    protected $table = 'fiscal_printer_devices';

    /** @var list<string> */
    protected $hidden = ['driver_config_encrypted'];

    protected function casts(): array
    {
        return [
            'driver_protocol' => DriverProtocol::class,
            'status' => DeviceStatus::class,
            'port' => 'integer',
            'timeout_ms' => 'integer',
            'vat_department_mapping_json' => 'array',
            'payment_terminal_config_json' => 'array',
            'driver_config_encrypted' => 'encrypted:array',
            'last_ping_at' => 'datetime',
            'last_z_closure_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function storeWarehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'store_warehouse_id');
    }

    /**
     * @return BelongsTo<PosTerminal, $this>
     */
    public function posTerminal(): BelongsTo
    {
        return $this->belongsTo(PosTerminal::class, 'pos_terminal_id');
    }

    /**
     * @return HasMany<FiscalReceiptEmission, $this>
     */
    public function emissions(): HasMany
    {
        return $this->hasMany(FiscalReceiptEmission::class, 'fiscal_device_id');
    }

    /**
     * @return HasMany<DailyCorrispettiviClosure, $this>
     */
    public function closures(): HasMany
    {
        return $this->hasMany(DailyCorrispettiviClosure::class, 'fiscal_device_id');
    }

    public function driverSetting(string $key): ?string
    {
        $value = ($this->driver_config_encrypted ?? [])[$key] ?? null;

        return is_string($value) && $value !== '' ? $value : null;
    }
}
