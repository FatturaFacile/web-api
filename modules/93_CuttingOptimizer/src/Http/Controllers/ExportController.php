<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\CuttingOptimizer\Application\Export\CsvCutListExporter;
use Modules\CuttingOptimizer\Application\Export\CuttingExporter;
use Modules\CuttingOptimizer\Application\Export\DxfLayoutExporter;
use Modules\CuttingOptimizer\Application\Export\GCodeProgramExporter;
use Modules\CuttingOptimizer\Application\Export\JobExportData;
use Modules\CuttingOptimizer\Application\Export\LabelSheetPdf;
use Modules\CuttingOptimizer\Application\Export\XmlCutSchemaExporter;
use Modules\CuttingOptimizer\Http\Controllers\Concerns\InteractsWithCutting;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use OpenApi\Attributes as OA;

/**
 * CNC and shop-floor exports of a solved job: CSV cut list, XML cut schema, DXF layout, ISO G-code and the printable cut sheets with labels (PDF).
 */
final class ExportController extends Controller
{
    use ApiResponse;
    use InteractsWithCutting;

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/export/csv', operationId: 'cuttingExportCsv', summary: 'Cut list for saws and panel saws (CSV)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'CSV file')])]
    public function csv(string $id, CsvCutListExporter $exporter, JobExportData $data): Response
    {
        return $this->download($id, $exporter, $data);
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/export/xml', operationId: 'cuttingExportXml', summary: 'Structured machine / ERP cut schema (XML)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'XML file')])]
    public function xml(string $id, XmlCutSchemaExporter $exporter, JobExportData $data): Response
    {
        return $this->download($id, $exporter, $data);
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/export/dxf', operationId: 'cuttingExportDxf', summary: '2D vector layout with layers for stock, parts, cut lines, defects and remnants (DXF)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'DXF file')])]
    public function dxf(string $id, DxfLayoutExporter $exporter, JobExportData $data): Response
    {
        return $this->download($id, $exporter, $data);
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/export/gcode', operationId: 'cuttingExportGcode', summary: 'ISO G-code cutting program (G00 / G01 / M03 / M05)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'G-code file')])]
    public function gcode(string $id, GCodeProgramExporter $exporter, JobExportData $data): Response
    {
        return $this->download($id, $exporter, $data);
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/labels/pdf', operationId: 'cuttingLabelsPdf', summary: 'Printable cut sheets and thermal piece / remnant barcode labels (PDF)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'PDF file')])]
    public function labels(string $id, LabelSheetPdf $pdf): Response
    {
        $job = OptimizationJob::query()->findOrFail($id);
        Gate::authorize('view', $job);

        return response($pdf->render($id), 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'attachment; filename="'.$job->job_code.'-labels.pdf"',
        ]);
    }

    private function download(string $id, CuttingExporter $exporter, JobExportData $data): Response
    {
        $job = OptimizationJob::query()->findOrFail($id);
        Gate::authorize('view', $job);

        return response($exporter->render($data->load($id)), 200, [
            'Content-Type' => $exporter->contentType(),
            'Content-Disposition' => 'attachment; filename="'.$job->job_code.'.'.$exporter->extension().'"',
        ]);
    }
}
