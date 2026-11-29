<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Carbon;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Picking\Enums\ScaleMode;

/**
 * Reads the scale of a packing station. A serial bridge on the workbench pushes its readings (kept for a few seconds),
 * a network scale is asked over TCP (one line with the weight, in kg or g), manual and theoretical stations have no
 * scale to read.
 */
final class PackingScaleService
{
    /**
     * @return array{mode: string, available: bool, weight_kg: string|null, read_at: string|null}
     */
    public function read(PackingStation $station): array
    {
        $mode = ScaleMode::from($station->scale_mode);

        return match ($mode) {
            ScaleMode::SerialBridge => $this->fromBridge($station),
            ScaleMode::NetworkTcp => $this->fromNetwork($station),
            default => ['mode' => $mode->value, 'available' => false, 'weight_kg' => null, 'read_at' => null],
        };
    }

    /**
     * Stores a reading pushed by the bridge of the workbench.
     */
    public function push(PackingStation $station, string $weightKg): PackingStation
    {
        if ($station->scale_mode !== ScaleMode::SerialBridge->value) {
            throw new BusinessRuleException(__('wms_picking.errors.scale_not_bridge'));
        }

        $station->update(['last_scale_weight_kg' => $weightKg, 'last_scale_at' => Carbon::now()]);

        return $station->refresh();
    }

    /**
     * The first weight in a line sent by a scale ("ST,GS,  1.250 kg", "820 g", "0.5"): in kilograms, three decimals.
     */
    public static function parseWeight(string $line): ?string
    {
        if (preg_match('/(\d+(?:[.,]\d+)?)\s*(kg|g)?/i', $line, $match) !== 1) {
            return null;
        }

        $value = (float) str_replace(',', '.', $match[1]);

        if (strtolower($match[2] ?? 'kg') === 'g') {
            $value /= 1000;
        }

        return number_format($value, 3, '.', '');
    }

    /**
     * @return array{mode: string, available: bool, weight_kg: string|null, read_at: string|null}
     */
    private function fromBridge(PackingStation $station): array
    {
        $fresh = $station->last_scale_at !== null
            && $station->last_scale_weight_kg !== null
            && $station->last_scale_at->diffInSeconds(Carbon::now(), true) <= (int) config('wms_picking.scale.reading_ttl_seconds', 30);

        return [
            'mode' => ScaleMode::SerialBridge->value,
            'available' => $fresh,
            'weight_kg' => $fresh ? (string) $station->last_scale_weight_kg : null,
            'read_at' => $station->last_scale_at?->toIso8601String(),
        ];
    }

    /**
     * @return array{mode: string, available: bool, weight_kg: string|null, read_at: string|null}
     */
    private function fromNetwork(PackingStation $station): array
    {
        $unavailable = ['mode' => ScaleMode::NetworkTcp->value, 'available' => false, 'weight_kg' => null, 'read_at' => null];

        if ($station->scale_endpoint === null || preg_match('/^[A-Za-z0-9.\-]+:\d{2,5}$/', $station->scale_endpoint) !== 1) {
            return $unavailable;
        }

        $timeout = (int) config('wms_picking.scale.tcp_timeout_seconds', 2);
        $socket = @stream_socket_client('tcp://'.$station->scale_endpoint, $errorCode, $errorMessage, $timeout);

        if ($socket === false) {
            return $unavailable;
        }

        stream_set_timeout($socket, $timeout);
        $line = fgets($socket, 128);
        fclose($socket);
        $weight = $line !== false ? self::parseWeight($line) : null;

        if ($weight === null) {
            return $unavailable;
        }

        $station->update(['last_scale_weight_kg' => $weight, 'last_scale_at' => Carbon::now()]);

        return ['mode' => ScaleMode::NetworkTcp->value, 'available' => true, 'weight_kg' => $weight, 'read_at' => Carbon::now()->toIso8601String()];
    }
}
