<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Queries\NotaryQueries;
use Modules\NotaryVertical\Application\Services\NotarialTaxCalculatorService;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Http\Requests\QuoteRequest;
use Modules\NotaryVertical\Models\DeedDossier;
use OpenApi\Attributes as OA;

/**
 * Notary desk dashboard and the interactive tax and fee simulator.
 */
final class SimulatorController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/notary/dashboard', operationId: 'notaryDashboard', summary: 'KPIs, upcoming stipulations and compliance alerts of the notary desk', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(NotaryQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', DeedDossier::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/notary/simulator/quote', operationId: 'notarySimulatorQuote', summary: 'Instant quote of the taxes, fees, VAT and withholding of a deed (nothing is stored)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Quote')])]
    public function quote(QuoteRequest $request, NotarialTaxCalculatorService $calculator): JsonResponse
    {
        Gate::authorize('viewAny', DeedDossier::class);
        $quote = $calculator->quote($request->validated());
        unset($quote['cents']);

        return $this->successResponse($quote, $this->message('quoted'));
    }
}
