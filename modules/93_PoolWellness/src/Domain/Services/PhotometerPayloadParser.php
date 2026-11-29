<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Services;

use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;

/**
 * Reads the structured payload of a digital photometer (PoolLab, Lovibond Bluetooth sync) or of the telemetry of a dosing controller into the
 * readings of the vertical. Vendor field names are matched through an alias table (case, spaces, dashes and underscores are ignored); values must
 * already be in mg/L, g/L, mV and degrees Celsius.
 *
 *   POOLLAB     {"timestamp": "...", "measurements": [{"parameter": "Free Chlorine", "value": 1.1, "unit": "mg/L"}, ...]}
 *   LOVIBOND    {"timestamp": "...", "results": [{"test": "pH", "result": 7.4}, ...]}
 *   CONTROLLER  {"timestamp": "...", "readings": {"ph": 7.2, "redox_mv": 720, ...}} or the same map at the top level
 */
final class PhotometerPayloadParser
{
    /** @var array<string, string> normalised alias => reading key */
    private array $index = [];

    /**
     * @param  array<string, list<string>>  $aliases  reading key => vendor names
     */
    public function __construct(array $aliases)
    {
        foreach ($aliases as $key => $names) {
            foreach ([$key, ...$names] as $name) {
                $this->index[$this->normalise($name)] = $key;
            }
        }
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array{readings: array<string, float>, measured_at: string|null, unmatched: list<string>}
     *
     * @throws PoolWellnessException unrecognized_payload
     */
    public function parse(string $device, array $payload): array
    {
        $pairs = match ($device) {
            'POOLLAB' => $this->listPairs((array) ($payload['measurements'] ?? []), ['parameter', 'name'], ['value']),
            'LOVIBOND' => $this->listPairs((array) ($payload['results'] ?? []), ['test', 'parameter', 'name'], ['result', 'value']),
            default => $this->mapPairs(isset($payload['readings']) && is_array($payload['readings']) ? $payload['readings'] : $payload),
        };

        $readings = [];
        $unmatched = [];

        foreach ($pairs as [$name, $value]) {
            $key = $this->index[$this->normalise($name)] ?? null;

            if ($key === null) {
                $unmatched[] = $name;

                continue;
            }

            if (is_numeric($value)) {
                $readings[$key] = (float) $value;
            }
        }

        if ($readings === []) {
            throw PoolWellnessException::because('unrecognized_payload');
        }

        $timestamp = $payload['timestamp'] ?? $payload['measured_at'] ?? null;

        return ['readings' => $readings, 'measured_at' => is_string($timestamp) ? $timestamp : null, 'unmatched' => $unmatched];
    }

    /**
     * @param  array<int|string, mixed>  $rows
     * @param  list<string>  $nameFields
     * @param  list<string>  $valueFields
     * @return list<array{0: string, 1: mixed}>
     */
    private function listPairs(array $rows, array $nameFields, array $valueFields): array
    {
        $pairs = [];

        foreach ($rows as $row) {
            if (! is_array($row)) {
                continue;
            }

            $name = null;
            $value = null;

            foreach ($nameFields as $field) {
                if (isset($row[$field]) && is_string($row[$field])) {
                    $name = $row[$field];

                    break;
                }
            }

            foreach ($valueFields as $field) {
                if (array_key_exists($field, $row)) {
                    $value = $row[$field];

                    break;
                }
            }

            if ($name !== null) {
                $pairs[] = [$name, $value];
            }
        }

        return $pairs;
    }

    /**
     * @param  array<int|string, mixed>  $map
     * @return list<array{0: string, 1: mixed}>
     */
    private function mapPairs(array $map): array
    {
        $pairs = [];

        foreach ($map as $name => $value) {
            if (is_string($name) && ! is_array($value)) {
                $pairs[] = [$name, $value];
            }
        }

        return $pairs;
    }

    private function normalise(string $name): string
    {
        return (string) preg_replace('/[\s_\-.]+/', '', mb_strtolower($name));
    }
}
