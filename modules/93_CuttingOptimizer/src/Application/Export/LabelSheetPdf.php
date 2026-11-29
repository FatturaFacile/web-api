<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

use App\Contracts\PdfGenerator;
use App\Enums\BarcodeType;
use App\Services\Inventory\BarcodeService;
use Modules\CuttingOptimizer\Application\Services\LabelPayloadBuilder;
use Modules\CuttingOptimizer\Models\Placement;

/**
 * Printable cut sheets (one per pattern) followed by the thermal piece labels and the labels of the remnants the job creates, with Code128 and QR
 * barcodes. All texts come from the `cutting_optimizer.pdf` dictionary of the language of the request.
 */
final class LabelSheetPdf
{
    public function __construct(
        private readonly PdfGenerator $pdf,
        private readonly BarcodeService $barcodes,
        private readonly LabelPayloadBuilder $labels,
        private readonly JobExportData $exportData,
    ) {}

    public function render(string $jobId): string
    {
        $data = $this->exportData->load($jobId);
        $job = $data['job'];
        $pieces = [];
        $remnants = [];

        foreach ($data['patterns'] as $entry) {
            $pattern = $entry['pattern'];

            /** @var Placement $placement */
            foreach ($entry['placements'] as $placement) {
                $payload = $this->labels->forPlacement($job, $pattern, $placement);
                $payload['barcode_src'] = $this->svg(BarcodeType::Code128, $payload['barcode']['value']);
                $payload['qr_src'] = $this->svg(BarcodeType::QrCode, $payload['qr']['value']);
                $pieces[] = $payload;
            }

            foreach ($pattern->created_remnant_specs ?? [] as $spec) {
                $payload = $this->labels->forRemnant($job, $pattern, $spec);
                $payload['barcode_src'] = $this->svg(BarcodeType::Code128, $payload['barcode']['value']);
                $payload['qr_src'] = $this->svg(BarcodeType::QrCode, $payload['qr']['value']);
                $remnants[] = $payload;
            }
        }

        return $this->pdf->render('cutting-optimizer::labels', ['job' => $job, 'patterns' => $data['patterns'], 'pieces' => $pieces, 'remnants' => $remnants]);
    }

    private function svg(BarcodeType $type, string $value): string
    {
        return 'data:image/svg+xml;base64,'.base64_encode($this->barcodes->svg($type, $value, 2, 40));
    }
}
