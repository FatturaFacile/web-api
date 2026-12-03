<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Data;

use Carbon\CarbonImmutable;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;

/**
 * One sample sent by an edge collector. Counters are cumulative values of the controller (deltas are derived server side); `*_delta` fields may be
 * sent instead by collectors that compute them locally.
 */
final readonly class TelemetrySampleData
{
    /**
     * @param  array<string, mixed>|null  $raw
     */
    public function __construct(
        public CarbonImmutable $recordedAt,
        public MachineStatus $status,
        public ?float $goodCounter,
        public ?float $scrapCounter,
        public ?float $goodDelta,
        public ?float $scrapDelta,
        public ?float $powerKw,
        public ?float $energyKwh,
        public ?string $alarmCode,
        public ?string $workOrderNumber,
        public ?string $partProgramCode,
        public ?string $sampleKey,
        public ?array $raw,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        $number = static fn (string $key): ?float => isset($data[$key]) && is_numeric($data[$key]) ? (float) $data[$key] : null;
        $text = static fn (string $key): ?string => isset($data[$key]) && is_scalar($data[$key]) && (string) $data[$key] !== '' ? (string) $data[$key] : null;

        return new self(
            CarbonImmutable::parse((string) $data['recorded_at']),
            MachineStatus::fromController(isset($data['machine_status']) && (is_scalar($data['machine_status'])) ? $data['machine_status'] : null),
            $number('good_parts_counter'),
            $number('scrap_parts_counter'),
            $number('good_parts_delta'),
            $number('scrap_parts_delta'),
            $number('instant_power_kw'),
            $number('cumulative_energy_kwh'),
            $text('alarm_code'),
            $text('work_order_number'),
            $text('part_program_code'),
            $text('sample_key'),
            isset($data['raw_payload']) && is_array($data['raw_payload']) ? $data['raw_payload'] : null,
        );
    }

    /** Stable identity of the sample, used for the idempotent replay of batches. */
    public function key(string $gatewayId): string
    {
        return $this->sampleKey ?? hash('sha256', implode('|', [
            $gatewayId, $this->recordedAt->format('Y-m-d\TH:i:s.u'), $this->status->value, $this->goodCounter ?? '', $this->scrapCounter ?? '', $this->energyKwh ?? '',
        ]));
    }
}
