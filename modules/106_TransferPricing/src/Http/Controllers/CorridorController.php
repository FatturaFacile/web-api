<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\TransferPricing\Application\Services\AgreementService;
use Modules\TransferPricing\Application\Services\AllocationRunService;
use Modules\TransferPricing\Application\Services\OecdBenchmarkCorridorService;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use Modules\TransferPricing\Http\Requests\YearEndAdjustmentRequest;
use Modules\TransferPricing\Http\Resources\DossierResource;
use Modules\TransferPricing\Http\Resources\RunInvoiceResource;
use Modules\TransferPricing\Http\Resources\RunResource;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use OpenApi\Attributes as OA;

/**
 * OECD arm's length corridor monitor and the year-end transfer pricing adjustment.
 */
final class CorridorController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/transfer-pricing/corridor-monitor', operationId: 'transferPricingCorridorMonitor', summary: 'Profit level indicators of every active agreement against the interquartile range of the benchmark', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Monitor')])]
    public function monitor(Request $request, OecdBenchmarkCorridorService $service): JsonResponse
    {
        Gate::authorize('viewAny', IntercompanyAgreement::class);
        $year = (int) $request->query('fiscal_year', (string) now()->year);
        $asOf = $request->query('as_of') ? CarbonImmutable::parse((string) $request->query('as_of')) : null;
        $buffer = $request->query('buffer_pct') !== null && $request->query('buffer_pct') !== '' ? (float) $request->query('buffer_pct') : null;

        return $this->successResponse($service->monitor($year, $asOf, $buffer), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements/{id}/year-end-adjustment/preview', operationId: 'transferPricingYearEndPreview', summary: 'Year-end transfer pricing adjustment (true-up / true-down) that brings the entity back to the median', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function preview(YearEndAdjustmentRequest $request, string $id, AgreementService $agreements, OecdBenchmarkCorridorService $service): JsonResponse
    {
        $agreement = $agreements->find($id);
        Gate::authorize('view', $agreement);
        $data = $request->validated();

        return $this->successResponse($service->adjustment($agreement, (int) $data['fiscal_year'], $this->indicator($data)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements/{id}/year-end-adjustment', operationId: 'transferPricingYearEndStore', summary: 'Generate the year-end adjustment run of an agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 201, description: 'Run')])]
    public function store(YearEndAdjustmentRequest $request, string $id, AgreementService $agreements, OecdBenchmarkCorridorService $corridors, AllocationRunService $runs): JsonResponse
    {
        $agreement = $agreements->find($id);
        Gate::authorize('create', AllocationRun::class);
        $data = $request->validated();
        $year = (int) $data['fiscal_year'];
        $run = $runs->createYearEnd($agreement, $year, $corridors->adjustment($agreement, $year, $this->indicator($data)), $data['notes'] ?? null, $this->userId());
        $dossier = $runs->dossierOf($run);

        return $this->createdResponse(
            (new RunResource($run->refresh()))->resolve() + $runs->detail($run) + [
                'invoices' => RunInvoiceResource::collection($runs->invoices($run))->resolve(),
                'dossier' => $dossier === null ? null : (new DossierResource($dossier))->resolve(),
            ],
            $this->message('adjustment_created'),
        );
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function indicator(array $data): ?ProfitLevelIndicator
    {
        return isset($data['indicator']) ? ProfitLevelIndicator::from((string) $data['indicator']) : null;
    }
}
