<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\TransferPricing\Application\Services\AllocationRunService;
use Modules\TransferPricing\Application\Services\CountryFileDossierGenerator;
use Modules\TransferPricing\Application\Services\DossierExporter;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use Modules\TransferPricing\Http\Requests\ActionRequest;
use Modules\TransferPricing\Http\Requests\VerifyDossierRequest;
use Modules\TransferPricing\Http\Resources\DossierResource;
use Modules\TransferPricing\Models\CountryFileDossier;
use OpenApi\Attributes as OA;

/**
 * Benefit test evidentiary dossier: Italian country file and Swiss ESTV dossier.
 */
final class DossierController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/transfer-pricing/dossiers', operationId: 'transferPricingDossiersIndex', summary: 'List the stored dossiers', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossiers')])]
    public function index(CountryFileDossierGenerator $service): JsonResponse
    {
        Gate::authorize('viewAny', CountryFileDossier::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), DossierResource::class);
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/dossiers/{id}', operationId: 'transferPricingDossiersShow', summary: 'A dossier', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function show(string $id, CountryFileDossierGenerator $service): JsonResponse
    {
        $dossier = $service->find($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse(new DossierResource($dossier), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/runs/{id}/dossier', operationId: 'transferPricingRunsDossier', summary: 'The dossier of a run', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function forRun(string $id, AllocationRunService $runs, CountryFileDossierGenerator $service): JsonResponse
    {
        Gate::authorize('view', $runs->find($id));

        return $this->successResponse(new DossierResource($service->forRunId($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/runs/{id}/dossier/generate', operationId: 'transferPricingRunsDossierGenerate', summary: 'Generate or refresh the dossier of a run that is not yet locked', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function generateForRun(ActionRequest $request, string $id, AllocationRunService $runs, CountryFileDossierGenerator $service): JsonResponse
    {
        Gate::authorize('update', $runs->find($id));

        return $this->successResponse(new DossierResource($service->forRun($runs->find($id))), $this->message('dossier_generated'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/dossiers/fiscal-year/{year}', operationId: 'transferPricingDossiersFiscalYear', summary: 'Preview of the dossier of a fiscal year (not stored)', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function fiscalYear(int $year, CountryFileDossierGenerator $service): JsonResponse
    {
        Gate::authorize('viewAny', CountryFileDossier::class);

        return $this->successResponse(new DossierResource($service->forFiscalYear($year, false)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/dossiers/fiscal-year/{year}/generate', operationId: 'transferPricingDossiersFiscalYearGenerate', summary: 'Generate and store the dossier of a fiscal year', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function generateFiscalYear(ActionRequest $request, int $year, CountryFileDossierGenerator $service): JsonResponse
    {
        Gate::authorize('create', CountryFileDossier::class);

        return $this->successResponse(new DossierResource($service->forFiscalYear($year, true)), $this->message('dossier_generated'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/dossiers/{id}/verify', operationId: 'transferPricingDossiersVerify', summary: 'Verify a dossier', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function verify(VerifyDossierRequest $request, string $id, CountryFileDossierGenerator $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->verify($id, $request->validated('note'), $this->requiredUserId())), $this->message('dossier_verified'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/dossiers/{id}/export', operationId: 'transferPricingDossiersExport', summary: 'Export a dossier as JSON, CSV, XLSX or PDF', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(Request $request, string $id, CountryFileDossierGenerator $service, DossierExporter $exporter): Response
    {
        $dossier = $service->find($id);
        Gate::authorize('export', CountryFileDossier::class);
        $file = $exporter->export($dossier, (string) $request->query('format', 'pdf'), (string) $request->query('section', 'all'));

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'Cache-Control' => 'private, no-store',
        ]);
    }
}
