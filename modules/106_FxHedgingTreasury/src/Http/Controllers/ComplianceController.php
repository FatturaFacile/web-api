<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FxHedgingTreasury\Application\Services\ComplianceReportService;
use Modules\FxHedgingTreasury\Application\Services\SafeHarbourService;
use Modules\FxHedgingTreasury\Http\Controllers\Concerns\InteractsWithFxHedging;
use Modules\FxHedgingTreasury\Http\Requests\StoreSafeHarbourRateRequest;
use Modules\FxHedgingTreasury\Http\Resources\ComplianceFindingResource;
use Modules\FxHedgingTreasury\Http\Resources\SafeHarbourRateResource;
use OpenApi\Attributes as OA;

/**
 * ESTV / AFC safe harbour rates, the compliance audit trail and the OIC 32 / FER 27 disclosure report.
 */
final class ComplianceController extends Controller
{
    use ApiResponse;
    use InteractsWithFxHedging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-hedging/safe-harbour-rates', operationId: 'fxHedgingSafeHarbourRatesIndex', summary: 'ESTV / AFC annual safe harbour interest rates', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Rates')])]
    public function rates(Request $request, SafeHarbourService $service): JsonResponse
    {
        return $this->paged($service->paginate($request->query(), $this->perPage(50)), SafeHarbourRateResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-hedging/safe-harbour-rates', operationId: 'fxHedgingSafeHarbourRatesStore', summary: 'Store the safe harbour rate of a year, currency, direction and category', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Rate')])]
    public function storeRate(StoreSafeHarbourRateRequest $request, SafeHarbourService $service): JsonResponse
    {
        /** @var array{fiscal_year: int, currency: string, direction: string, category?: string|null, min_lending_rate?: string|float|int|null, max_borrowing_rate?: string|float|int|null, circular_reference?: string|null, notes?: string|null} $data */
        $data = $request->validated();

        return $this->createdResponse(new SafeHarbourRateResource($service->store($data, $this->userId())), $this->message('rate_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/compliance/findings', operationId: 'fxHedgingComplianceFindings', summary: 'Audit trail of the safe harbour checks (breaches, blocked operations, withholding tax at risk)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Findings')])]
    public function findings(Request $request, SafeHarbourService $service): JsonResponse
    {
        return $this->paged($service->findings($request->query(), $this->perPage()), ComplianceFindingResource::class);
    }

    #[OA\Get(path: '/api/v1/fx-hedging/compliance/report', operationId: 'fxHedgingComplianceReport', summary: 'OIC 32 Nota Integrativa / Swiss GAAP FER 27 disclosure of the derivatives of a year', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Report')])]
    public function report(Request $request, ComplianceReportService $service): JsonResponse
    {
        $year = (int) $request->query('year', (string) now()->year);
        $jurisdiction = $request->query('jurisdiction');

        return $this->successResponse($service->report($year, is_string($jurisdiction) && $jurisdiction !== '' ? $jurisdiction : null), $this->message('report_ready'));
    }
}
