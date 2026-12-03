<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\StrategicFinancialPlanning\Application\Services\ExportService;
use Modules\StrategicFinancialPlanning\Application\Services\PlanService;
use Modules\StrategicFinancialPlanning\Http\Controllers\Concerns\InteractsWithPlanning;
use OpenApi\Attributes as OA;

/**
 * Bank model (Excel with live formulas) and board pack (PDF) of a scenario.
 */
final class ExportController extends Controller
{
    use InteractsWithPlanning;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}/export/excel', operationId: 'financialScenariosExportExcel', summary: 'Download the executive bank model (.xlsx with live formulas)', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Workbook')])]
    public function excel(string $id, string $scenarioId, PlanService $plans, ExportService $service): Response
    {
        Gate::authorize('view', $plans->find($id));

        return $this->download($service->excel($id, $scenarioId, $this->locale()));
    }

    #[OA\Get(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}/export/pdf', operationId: 'financialScenariosExportPdf', summary: 'Download the board pack (.pdf)', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function pdf(string $id, string $scenarioId, PlanService $plans, ExportService $service): Response
    {
        Gate::authorize('view', $plans->find($id));

        return $this->download($service->pdf($id, $scenarioId, $this->locale()));
    }

    /**
     * @param  array{content: string, filename: string, mime: string}  $file
     */
    private function download(array $file): Response
    {
        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'Content-Length' => (string) strlen($file['content']),
        ]);
    }
}
