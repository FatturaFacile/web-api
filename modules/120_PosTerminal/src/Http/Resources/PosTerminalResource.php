<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Resources;

use App\Models\PosSession;
use App\Models\PosTerminal;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PosTerminal\Application\Services\TerminalSettings;
use Modules\PosTerminal\Domain\Enums\SessionStatus;

/**
 * @mixin PosTerminal
 */
final class PosTerminalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $open = PosSession::query()
            ->where('pos_terminal_id', $this->id)
            ->whereIn('status', [SessionStatus::OPEN->value, SessionStatus::CLOSING_CONTROL->value])
            ->value('id');

        return [
            'id' => (string) $this->id,
            'terminal_code' => $this->terminal_code,
            'name' => $this->name,
            'warehouse_id' => $this->warehouse_id,
            'legal_entity_id' => $this->legal_entity_id,
            'default_price_list_id' => $this->default_price_list_id,
            'fiscal_device_id' => $this->fiscal_device_id,
            'allow_offline_mode' => (bool) $this->allow_offline_mode,
            'jurisdiction' => $this->jurisdiction ?? 'IT',
            'settings' => TerminalSettings::of($this->resource)->toArray(),
            'is_active' => (bool) $this->is_active,
            'open_session_id' => $open === null ? null : (string) $open,
        ];
    }
}
