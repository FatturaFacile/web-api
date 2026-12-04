<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\Storage;
use Illuminate\Validation\ValidationException;
use Modules\Sustainability\Models\EsgDisclosureReport;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Support\EsgTexts;

/**
 * Generates and archives the audit-ready deliverables of a reporting period for a standard (EFRAG VSME, EU CSRD / ESRS, Swiss
 * Art. 964a CO): the PDF report, the XBRL instance document or the JSON audit package. The file is stored with its SHA-256 and
 * the payload it was rendered from, so the filing can be verified and reproduced later.
 */
final readonly class EsgReportGeneratorService
{
    public const string Disk = 'local';

    public function __construct(
        private EsgDisclosureDataBuilder $data,
        private EsgPdfRenderer $pdf,
        private EsgXbrlRenderer $xbrl,
        private SustainabilityLedger $ledger,
    ) {}

    public function generate(EsgReportingPeriod $period, string $standard, string $format, string $locale, ?string $actorId): EsgDisclosureReport
    {
        if (! in_array($standard, EsgReportingPeriod::Standards, true) || ! in_array($format, EsgDisclosureReport::Formats, true)) {
            throw ValidationException::withMessages(['format' => [__('sustainability_errors.report.unsupported')]]);
        }

        $locale = EsgTexts::locale($locale);
        $generatedAt = CarbonImmutable::now();
        $payload = $this->data->build($period, $standard);

        $content = match ($format) {
            EsgDisclosureReport::FormatPdf => $this->pdf->pdf($payload, $locale, $generatedAt),
            EsgDisclosureReport::FormatXbrl => $this->xbrl->xml($payload, (string) $period->tenant_id),
            default => (string) json_encode($payload, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR),
        };

        $fileName = sprintf('esg-%s-%s-%s.%s', strtolower($standard), $period->year ?? $period->starts_on->format('Y'), $generatedAt->format('YmdHis'), $this->extension($format));
        $path = "esg-reports/{$period->tenant_id}/{$period->id}/{$fileName}";
        Storage::disk(self::Disk)->put($path, $content);

        $report = EsgDisclosureReport::create([
            'tenant_id' => $period->tenant_id,
            'reporting_period_id' => $period->id,
            'standard' => $standard,
            'format' => $format,
            'locale' => $locale,
            'disk' => self::Disk,
            'file_path' => $path,
            'file_name' => $fileName,
            'size_bytes' => strlen($content),
            'checksum_sha256' => hash('sha256', $content),
            'generated_by' => $actorId,
            'generated_at' => $generatedAt,
            'payload_snapshot' => $payload,
        ]);

        $this->ledger->record('ESG_REPORT_GENERATED', $report, ['standard' => $standard, 'format' => $format, 'checksum_sha256' => $report->checksum_sha256]);

        return $report;
    }

    /**
     * Verifies the stored file against the checksum recorded at generation time.
     */
    public function isIntact(EsgDisclosureReport $report): bool
    {
        $disk = Storage::disk($report->disk);

        return $disk->exists($report->file_path) && hash('sha256', (string) $disk->get($report->file_path)) === $report->checksum_sha256;
    }

    public function mimeType(EsgDisclosureReport $report): string
    {
        return match ($report->format) {
            EsgDisclosureReport::FormatPdf => 'application/pdf',
            EsgDisclosureReport::FormatXbrl => 'application/xml',
            default => 'application/json',
        };
    }

    private function extension(string $format): string
    {
        return match ($format) {
            EsgDisclosureReport::FormatPdf => 'pdf',
            EsgDisclosureReport::FormatXbrl => 'xbrl',
            default => 'json',
        };
    }
}
