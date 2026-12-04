<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Contracts;

use Carbon\CarbonInterface;

/**
 * Country specific evidence the telemetry has to provide: Italy (Industria 4.0 Allegato A, Transizione 5.0) and Switzerland (EnAW / SvizzeraEnergia,
 * IEC 62443). The strategy turns the recorded telemetry into the report of the country.
 */
interface Industry40TelemetryComplianceStrategyInterface
{
    /** Country the strategy serves (ISO 3166-1 alpha-2). */
    public function country(): string;

    /** Profile code shown to the client ('IT' | 'CH'). */
    public function profile(): string;

    /**
     * @return array{profile: string, country: string, period: array{from: string, to: string}, generated_at: string, summary: array<string, scalar|null>, sections: array<string, mixed>}
     */
    public function report(CarbonInterface $from, CarbonInterface $to): array;

    /**
     * Flat rows of the report for the CSV export: [section, key, value].
     *
     * @param  array<string, mixed>  $report
     * @return list<array{0: string, 1: string, 2: string}>
     */
    public function csvRows(array $report): array;

    /** Title of the printable report (translation key of the lang file industrial_iot.reports). */
    public function titleKey(): string;
}
