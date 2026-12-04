<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ItalianVat\Http\Controllers\Concerns\ResolvesItalianVatContext;
use Modules\ItalianVat\Http\Requests\AnnualVatExportRequest;
use Modules\ItalianVat\Http\Requests\EmptyActionRequest;
use Modules\ItalianVat\Http\Resources\AnnualVatReconciliationResource;
use Modules\ItalianVat\Services\AnnualVatDeclarationExportService;
use Modules\ItalianVat\Services\AnnualVatReconciliationService;
use OpenApi\Attributes as OA;

/**
 * The annual VAT reconciliation.
 */
final class AnnualVatController extends Controller
{
    use ApiResponse;
    use ResolvesItalianVatContext;

    public function __construct(
        private readonly AnnualVatReconciliationService $annual,
        private readonly AnnualVatDeclarationExportService $export,
    ) {}

    #[OA\Get(path: '/api/v1/italian-vat/annual-vat/{year}/export', operationId: 'exportItalianVatAnnualDeclaration', summary: 'Export the summary of the annual VAT declaration', description: 'The working summary the declaration is prepared from (registers by rate and nature, periodic settlements, adjustments, payments and annual result) as an XML file (default), a PDF or JSON. It is not the fixed-length telematic file of the Agenzia delle Entrate. The year must have been calculated.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Italian VAT'], parameters: [new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer')), new OA\Parameter(name: 'format', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['xml', 'pdf', 'json']))], responses: [new OA\Response(response: 200, description: 'The summary file'), new OA\Response(response: 404, description: 'Not calculated yet')])]
    public function export(AnnualVatExportRequest $request, string $year): Response|JsonResponse
    {
        $format = (string) ($request->validated('format') ?? 'xml');

        return match ($format) {
            'pdf' => $this->downloadFile($this->export->pdf($this->tenantId(), (int) $year), 'application/pdf'),
            'json' => $this->successResponse($this->export->summary($this->tenantId(), (int) $year)),
            default => $this->downloadFile($this->export->xml($this->tenantId(), (int) $year), 'application/xml; charset=UTF-8'),
        };
    }

    /**
     * @param  array{file_name: string, content: string}  $file
     */
    private function downloadFile(array $file, string $mimeType): Response
    {
        return $this->download($file['content'], $file['file_name'], $mimeType);
    }

    #[OA\Get(path: '/api/v1/italian-vat/annual-vat/{year}', operationId: 'getItalianVatAnnualReconciliation', summary: 'The annual VAT reconciliation of a year', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Italian VAT'], parameters: [new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer'))], responses: [new OA\Response(response: 200, description: 'The reconciliation'), new OA\Response(response: 404, description: 'Not calculated yet')])]
    public function show(string $year): JsonResponse
    {
        return $this->successResponse(new AnnualVatReconciliationResource($this->annual->find($this->tenantId(), (int) $year)));
    }

    #[OA\Post(path: '/api/v1/italian-vat/annual-vat/{year}/calculate', operationId: 'calculateItalianVatAnnualReconciliation', summary: 'Calculate the annual VAT reconciliation', description: 'Adds up the periodic settlements, adjusts the deducted VAT with the definitive pro-rata, applies the credit of the previous year and the payments, and compares the result with the Erario c/IVA account.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Italian VAT'], parameters: [new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer'))], responses: [new OA\Response(response: 200, description: 'The reconciliation with its diagnostics'), new OA\Response(response: 409, description: 'The year is finalized')])]
    public function calculate(EmptyActionRequest $request, string $year): JsonResponse
    {
        return $this->successResponse(new AnnualVatReconciliationResource($this->annual->calculate($this->tenantId(), (int) $year)), 'Annual VAT calculated');
    }

    #[OA\Post(path: '/api/v1/italian-vat/annual-vat/{year}/finalize', operationId: 'finalizeItalianVatAnnualReconciliation', summary: 'Finalize the annual VAT reconciliation', description: 'Only a reconciled year can be finalized.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Italian VAT'], parameters: [new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer'))], responses: [new OA\Response(response: 200, description: 'The finalized reconciliation'), new OA\Response(response: 422, description: 'The year does not reconcile')])]
    public function finalize(EmptyActionRequest $request, string $year): JsonResponse
    {
        return $this->successResponse(new AnnualVatReconciliationResource($this->annual->finalize($this->tenantId(), $this->userId($request), (int) $year)), 'Annual VAT finalized');
    }
}
