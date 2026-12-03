<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Compliance;

use Carbon\CarbonInterface;
use Modules\IndustrialIot\Application\Queries\EnergyQueries;
use Modules\IndustrialIot\Domain\Contracts\Industry40TelemetryComplianceStrategyInterface;

/**
 * Shared frame of the country strategies: the envelope of the report and the flattening of it for the CSV export.
 */
abstract class AbstractComplianceStrategy implements Industry40TelemetryComplianceStrategyInterface
{
    public function __construct(protected readonly EnergyQueries $energy) {}

    /**
     * @param  array<string, scalar|null>  $summary
     * @param  array<string, mixed>  $sections
     * @return array{profile: string, country: string, period: array{from: string, to: string}, generated_at: string, summary: array<string, scalar|null>, sections: array<string, mixed>}
     */
    protected function envelope(CarbonInterface $from, CarbonInterface $to, array $summary, array $sections): array
    {
        return [
            'profile' => $this->profile(),
            'country' => $this->country(),
            'period' => ['from' => $from->toIso8601String(), 'to' => $to->toIso8601String()],
            'generated_at' => now()->toIso8601String(),
            'summary' => $summary,
            'sections' => $sections,
        ];
    }

    /**
     * @param  array<string, mixed>  $report
     * @return list<array{0: string, 1: string, 2: string}>
     */
    public function csvRows(array $report): array
    {
        $rows = [['meta', 'profile', (string) $report['profile']], ['meta', 'period_from', (string) $report['period']['from']], ['meta', 'period_to', (string) $report['period']['to']]];

        foreach ($report['summary'] as $key => $value) {
            $rows[] = ['summary', (string) $key, $this->scalar($value)];
        }

        foreach ($report['sections'] as $section => $content) {
            foreach ($this->flatten($content, '') as $key => $value) {
                $rows[] = [(string) $section, $key, $value];
            }
        }

        return $rows;
    }

    /**
     * @return array<string, string>
     */
    private function flatten(mixed $value, string $prefix): array
    {
        if (! is_array($value)) {
            return [$prefix => $this->scalar($value)];
        }

        $flat = [];

        foreach ($value as $key => $child) {
            $flat += $this->flatten($child, $prefix === '' ? (string) $key : $prefix.'.'.$key);
        }

        return $flat;
    }

    private function scalar(mixed $value): string
    {
        return match (true) {
            is_bool($value) => $value ? 'true' : 'false',
            $value === null => '',
            is_scalar($value) => (string) $value,
            default => (string) json_encode($value),
        };
    }
}
