<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TaxPaymentCompliance\Application\Commands\CalculateRavvedimentoOperosoCommand;
use Modules\TaxPaymentCompliance\Application\Handlers\CalculateRavvedimentoOperosoHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\SimulateRavvedimentoOperosoHandler;
use Modules\TaxPaymentCompliance\Application\Queries\SimulateRavvedimentoOperosoQuery;
use Modules\TaxPaymentCompliance\Http\Controllers\Concerns\InteractsWithTaxPayments;
use Modules\TaxPaymentCompliance\Http\Requests\RavvedimentoRequest;
use Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource;
use Modules\TaxPaymentCompliance\Http\Resources\RavvedimentoCalculationResource;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\TaxPaymentCompliance\Models\RavvedimentoOperosoCalculation;
use OpenApi\Attributes as OA;

/**
 * One-click ravvedimento operoso: the simulator, the stored calculation and the application of tax, penalty and interest rows to an F24.
 */
final class RavvedimentoController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxPayments;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/tax-payments/ravvedimento/simulate', operationId: 'taxPaymentsRavvedimentoSimulate', summary: 'Real time breakdown of the reduced penalty and of the day by day interest', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(RavvedimentoRequest $request, SimulateRavvedimentoOperosoHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', RavvedimentoOperosoCalculation::class);

        return $this->successResponse($handler->handle(new SimulateRavvedimentoOperosoQuery($request->validated())), $this->message('ravvedimento_simulated'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/ravvedimento', operationId: 'taxPaymentsRavvedimentoStore', summary: 'Store the calculation', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'Calculation')])]
    public function store(RavvedimentoRequest $request, CalculateRavvedimentoOperosoHandler $handler): JsonResponse
    {
        Gate::authorize('create', RavvedimentoOperosoCalculation::class);

        /** @var RavvedimentoOperosoCalculation $calculation */
        $calculation = $handler->handle(new CalculateRavvedimentoOperosoCommand($request->validated(), $this->userId()));

        return $this->createdResponse(new RavvedimentoCalculationResource($calculation), $this->message('ravvedimento_simulated'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/f24/{id}/ravvedimento', operationId: 'taxPaymentsRavvedimentoApply', summary: 'Append the tax, penalty and interest rows of a ravvedimento to an F24 delegation', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'F24 delegation')])]
    public function apply(RavvedimentoRequest $request, string $id, CalculateRavvedimentoOperosoHandler $handler): JsonResponse
    {
        Gate::authorize('create', ItalianF24TaxDelegation::class);

        /** @var ItalianF24TaxDelegation $f24 */
        $f24 = $handler->handle(new CalculateRavvedimentoOperosoCommand($request->validated(), $this->userId(), $id));

        return $this->successResponse(new F24DelegationResource($f24), $this->message('ravvedimento_applied'));
    }
}
