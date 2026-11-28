<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Commands\GenerateEyewearComplianceDocumentsCommand;
use Modules\EyewearManufacturing\Application\Handlers\ComplianceHandler;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Application\Services\DocumentRenderer;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\GenerateComplianceRequest;
use Modules\EyewearManufacturing\Http\Resources\ComplianceRecordResource;
use Modules\EyewearManufacturing\Models\ComplianceRecord;
use OpenApi\Attributes as OA;

/**
 * Regulatory documents: declarations of conformity (EU MDR 2017/745, PPE 2016/425), GS1-128 UDI labels and the multilingual filter leaflet.
 */
final class ComplianceController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/compliance', operationId: 'eyewearComplianceIndex', summary: 'Declarations of conformity (filter by model, framework)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function index(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ComplianceRecord::class);

        return $this->successResponse(ComplianceRecordResource::collection($queries->compliance($this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/eyewear/compliance/generate', operationId: 'eyewearComplianceGenerate', summary: 'Generate the declaration of conformity, the UDI labels and the filter leaflet of a model', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Record')])]
    public function generate(GenerateComplianceRequest $request, ComplianceHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('create', ComplianceRecord::class);
        $record = $handler->generate(GenerateEyewearComplianceDocumentsCommand::fromArray($request->validated(), $this->userId()));

        return $this->createdResponse(new ComplianceRecordResource($queries->complianceRecord((string) $record->id)), $this->message('compliance_generated'));
    }

    #[OA\Get(path: '/api/v1/eyewear/compliance/{id}', operationId: 'eyewearComplianceShow', summary: 'One record with the UDI labels and the leaflet data', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function show(string $id, EyewearQueries $queries): JsonResponse
    {
        $record = $queries->complianceRecord($id);
        Gate::authorize('view', $record);

        return $this->successResponse(new ComplianceRecordResource($record), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eyewear/compliance/{id}/declaration', operationId: 'eyewearComplianceDeclaration', summary: 'Declaration of conformity as PDF (or HTML with ?format=html)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function declaration(Request $request, string $id, EyewearQueries $queries, DocumentRenderer $renderer): Response
    {
        $record = $queries->complianceRecord($id);
        Gate::authorize('view', $record);

        return $this->document($request, $renderer->declarationHtml($record, $this->locale($request)), fn (): string => $renderer->declarationPdf($record, $this->locale($request)), $record->declaration_number);
    }

    #[OA\Get(path: '/api/v1/eyewear/compliance/{id}/udi-labels', operationId: 'eyewearComplianceLabels', summary: 'GS1-128 UDI label sheet as PDF (or HTML with ?format=html)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function labels(Request $request, string $id, EyewearQueries $queries, DocumentRenderer $renderer): Response
    {
        $record = $queries->complianceRecord($id);
        Gate::authorize('view', $record);

        return $this->document($request, $renderer->labelsHtml($record, $this->locale($request)), fn (): string => $renderer->labelsPdf($record, $this->locale($request)), $record->declaration_number.'-udi');
    }

    #[OA\Get(path: '/api/v1/eyewear/compliance/{id}/leaflet', operationId: 'eyewearComplianceLeaflet', summary: 'Solar filter category leaflet in a language (?locale=) as PDF (or HTML with ?format=html)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function leaflet(Request $request, string $id, EyewearQueries $queries, DocumentRenderer $renderer): Response
    {
        $record = $queries->complianceRecord($id);
        Gate::authorize('view', $record);
        $locale = $this->locale($request);

        return $this->document($request, $renderer->leafletHtml($record, $locale), fn (): string => $renderer->leafletPdf($record, $locale), $record->declaration_number.'-leaflet-'.$locale);
    }

    private function locale(Request $request): string
    {
        $locale = (string) $request->query('locale', app()->getLocale());

        return in_array($locale, (array) config('eyewear.leaflet_locales'), true) ? $locale : 'en';
    }

    /**
     * @param  callable(): string  $pdf
     */
    private function document(Request $request, string $html, callable $pdf, string $name): Response
    {
        if ($request->query('format') === 'html') {
            return response($html, 200, ['Content-Type' => 'text/html; charset=utf-8']);
        }

        return response($pdf(), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$name.'.pdf"']);
    }
}
