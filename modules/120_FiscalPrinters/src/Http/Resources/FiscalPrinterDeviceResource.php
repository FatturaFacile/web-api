<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalPrinters\Domain\Services\ItalianVatDepartments;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * A fiscal device. The driver credentials are never returned, only whether any are set.
 *
 * @mixin FiscalPrinterDevice
 */
final class FiscalPrinterDeviceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'country_code' => $this->country_code,
            'driver_protocol' => $this->driver_protocol->value,
            'store_warehouse_id' => $this->store_warehouse_id,
            'pos_terminal_id' => $this->pos_terminal_id,
            'matricola_rt' => $this->matricola_rt,
            'ip_address_or_serial_port' => $this->ip_address_or_serial_port,
            'port' => $this->port,
            'timeout_ms' => $this->timeout_ms,
            'uid_mwst' => $this->uid_mwst,
            'vat_department_mapping' => $this->country_code === 'IT' ? ItalianVatDepartments::mapping($this->vat_department_mapping_json) : null,
            'payment_terminal_config' => $this->payment_terminal_config_json,
            'has_driver_config' => ($this->driver_config_encrypted ?? []) !== [],
            'status' => $this->status->value,
            'last_ping_at' => $this->last_ping_at?->toIso8601String(),
            'last_z_closure_at' => $this->last_z_closure_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
