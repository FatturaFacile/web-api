<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Resources;

use App\Models\PosTerminal;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * A till with its configuration.
 *
 * @mixin PosTerminal
 */
final class PosTerminalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'terminal_code' => $this->terminal_code,
            'name' => $this->name,
            'channel' => $this->channel,
            'branch_name' => $this->branch_name,
            'warehouse_id' => $this->warehouse_id,
            'price_list_id' => $this->price_list_id,
            'hardware_serial' => $this->hardware_serial,
            'rt_serial_number' => $this->rt_serial_number,
            'fiscal_printer_model' => $this->fiscal_printer_model,
            'payment_terminal_provider' => $this->payment_terminal_provider,
            'payment_methods' => $this->payment_methods ?? [],
            'offline_enabled' => (bool) $this->offline_enabled,
            'receipt_prefix' => $this->receipt_prefix,
            'is_active' => (bool) $this->is_active,
        ];
    }
}
