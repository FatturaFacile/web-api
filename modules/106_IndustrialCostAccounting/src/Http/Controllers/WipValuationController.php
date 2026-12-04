<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\IndustrialCostAccounting\Application\Commands\GenerateWipInventoryValuationCommand;
use Modules\IndustrialCostAccounting\Application\Handlers\GenerateWipInventoryValuationHandler;
use Modules\IndustrialCostAccounting\Application\Queries\IndustrialCostQueries;
use Modules\IndustrialCostAccounting\Application\Services\WipInventoryValuationExportService;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Http\Controllers\Concerns\InteractsWithIndustrialCosting;
use Modules\IndustrialCostAccounting\Http\Requests\GenerateWipValuationRequest;
use Modules\IndustrialCostAccounting\Http\Resources\WipValuationResource;
use OpenApi\Attributes as OA;

/**
 * Year-end valuation of WIP and finished goods (OIC 13 / CO and Swiss GAAP FER) with CSV, Excel, PDF and JSON export.
 */
final class WipValuationController extends Controller
{
    use ApiResponse;
    use InteractsWithIndustrialCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/industrial-accounting/wip-valuations', operationId: 'industrialWipValuationsIndex', summary: 'Valuation lines of a period', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Valuations')])]
    public function index(IndustrialCostQueries $queries): JsonResponse
    {
        return $this->paged($queries->valuations($this->intQuery('fiscal_year'), $this->intQuery('period_month'), $this->stringQuery('accounting_standard'), $this->perPage(100)), WipValuationResource::class);
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/wip-valuations/generate', operationId: 'industrialWipValuationsGenerate', summary: 'Generate the valuation schedule of a period', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 201, description: 'Valuations')])]
    public function generate(GenerateWipValuationRequest $request, GenerateWipInventoryValuationHandler $handler): JsonResponse
    {
        $data = $request->validated();
        $rows = $handler->handle(new GenerateWipInventoryValuationCommand(
            (int) $data['period_year'], (int) $data['period_month'], AccountingStandard::from($data['accounting_standard']), $data['lines'], $this->userId(),
        ));

        return $this->createdResponse(WipValuationResource::collection($rows), $this->message('generated'), [
            'total_valuation' => round((float) $rows->sum(static fn ($r): float => (float) $r->total_valuation), 4),
        ]);
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/wip-valuations/export', operationId: 'industrialWipValuationsExport', summary: 'Export the valuation schedule (csv, xlsx, pdf or json)', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(WipInventoryValuationExportService $service): Response
    {
        $year = $this->intQuery('fiscal_year');
        $month = $this->intQuery('period_month');
        $standard = AccountingStandard::tryFrom((string) $this->stringQuery('accounting_standard'));
        $format = (string) ($this->stringQuery('format') ?? 'csv');

        if ($year === null || $month === null || $standard === null || ! in_array($format, WipInventoryValuationExportService::FORMATS, true)) {
            throw IndustrialCostException::unprocessable('invalid_export_request');
        }

        $file = $service->export($year, $month, $standard, $format);

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
        ]);
    }
}
