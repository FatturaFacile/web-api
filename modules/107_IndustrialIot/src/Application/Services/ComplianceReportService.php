<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Modules\IndustrialIot\Application\Compliance\ChSwissmemSmartFactoryEnergyStrategy;
use Modules\IndustrialIot\Application\Compliance\ItIndustria40Transizione50PeriziaStrategy;
use Modules\IndustrialIot\Domain\Contracts\Industry40TelemetryComplianceStrategyInterface;

/**
 * Picks the compliance strategy of the country of the company and renders its report as JSON data, CSV or PDF.
 */
final class ComplianceReportService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ItIndustria40Transizione50PeriziaStrategy $italy,
        private readonly ChSwissmemSmartFactoryEnergyStrategy $switzerland,
        private readonly PdfGenerator $pdf,
    ) {}

    public function country(): string
    {
        $country = $this->tenantContext->getTenant()?->country;

        return strtoupper(is_string($country) && $country !== '' ? $country : (string) config('industrial_iot.default_country', 'IT'));
    }

    public function strategy(?string $country = null): Industry40TelemetryComplianceStrategyInterface
    {
        return match (strtoupper($country ?? $this->country())) {
            'CH' => $this->switzerland,
            default => $this->italy,
        };
    }

    /**
     * @return array{profile: string, country: string, period: array{from: string, to: string}, generated_at: string, summary: array<string, scalar|null>, sections: array<string, mixed>}
     */
    public function report(CarbonInterface $from, CarbonInterface $to): array
    {
        return $this->strategy()->report($from, $to);
    }

    /**
     * @param  array<string, mixed>  $report
     */
    public function csv(array $report): string
    {
        $handle = fopen('php://temp', 'r+');
        fputcsv($handle, ['section', 'key', 'value'], ',', '"', '\\');

        foreach ($this->strategy((string) $report['country'])->csvRows($report) as $row) {
            fputcsv($handle, $row, ',', '"', '\\');
        }

        rewind($handle);
        $content = (string) stream_get_contents($handle);
        fclose($handle);

        return "\xEF\xBB\xBF".$content;
    }

    /**
     * @param  array<string, mixed>  $report
     */
    public function pdf(array $report): string
    {
        $strategy = $this->strategy((string) $report['country']);

        return $this->pdf->render('industrial_iot::report', [
            'report' => $report,
            'title' => __($strategy->titleKey()),
            'rows' => $strategy->csvRows($report),
        ]);
    }
}
