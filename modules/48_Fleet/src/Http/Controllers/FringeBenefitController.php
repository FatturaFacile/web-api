<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Fleet\Application\Commands\CalculateMonthlyVehicleFringeBenefitCommand;
use Modules\Fleet\Application\Handlers\CalculateMonthlyVehicleFringeBenefitHandler;
use Modules\Fleet\Http\Controllers\Concerns\InteractsWithFleet;
use Modules\Fleet\Http\Requests\CalculateFringeBenefitRequest;
use Modules\Fleet\Http\Requests\RegisterSwissVatPrivateUseRequest;
use Modules\Fleet\Http\Resources\FringeBenefitResource;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\Fleet\Services\FringeBenefitService;
use Modules\Fleet\Services\SwissVatPrivateUseService;
use OpenApi\Attributes as OA;

/**
 * Monthly fringe benefit of the vehicles assigned to employees and its hand-over to payroll and to the Swiss VAT return.
 */
final class FringeBenefitController extends Controller
{
    use InteractsWithFleet;

    #[OA\Get(path: '/api/v1/fleet/fringe-benefits', operationId: 'listFleetFringeBenefits', description: 'The stored fringe benefit results of a month (period=YYYY-MM) with their payroll status. Filters: period (required), jurisdiction, legal_entity_id.', summary: 'List the fringe benefit of a month', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Results with the totals of the month', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', FleetFringeBenefitResult::class);
        $filters = $request->validate([
            'period' => ['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'jurisdiction' => ['nullable', 'in:IT,CH'],
            'legal_entity_id' => ['nullable', 'uuid'],
        ]);

        $results = FleetFringeBenefitResult::query()
            ->with(['vehicle:id,license_plate,make,model', 'employee'])
            ->where('tenant_id', $this->tenantId())
            ->where('period', $filters['period'])
            ->when(isset($filters['jurisdiction']), static fn ($query) => $query->where('jurisdiction', $filters['jurisdiction']))
            ->when(isset($filters['legal_entity_id']), static fn ($query) => $query->where('legal_entity_id', $filters['legal_entity_id']))
            ->orderBy('jurisdiction')->orderBy('created_at')
            ->get();

        $totals = [];

        foreach ($results->groupBy('jurisdiction') as $jurisdiction => $group) {
            $totals[$jurisdiction] = [
                'currency' => $group->first()->currency,
                'gross_benefit' => number_format((float) $group->sum('gross_benefit'), 2, '.', ''),
                'employee_withholding' => number_format((float) $group->sum('employee_withholding'), 2, '.', ''),
                'net_benefit' => number_format((float) $group->sum('net_benefit'), 2, '.', ''),
                'vat_private_share' => number_format((float) $group->sum('vat_private_share'), 2, '.', ''),
            ];
        }

        return response()->json(['data' => FringeBenefitResource::collection($results)->resolve(), 'meta' => ['period' => $filters['period'], 'totals' => $totals]]);
    }

    #[OA\Post(path: '/api/v1/fleet/fringe-benefits/calculate', operationId: 'calculateFleetFringeBenefits', description: 'Calculate the fringe benefit of every assigned vehicle for a month (IT: ACI tariff by powertrain or CO2 bracket; CH: 0.9% per month, minimum CHF 150) and, with sync_payroll, hand it to payroll (CH: wage input 4010, box 2.2 of the salary certificate; IT: ready for the attendance validation of the Italian payroll). Vehicles that lack a figure are listed in skipped.', summary: 'Calculate the monthly fringe benefit', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Results and skipped vehicles', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function calculate(CalculateFringeBenefitRequest $request, CalculateMonthlyVehicleFringeBenefitHandler $handler): JsonResponse
    {
        $this->authorize('create', FleetFringeBenefitResult::class);
        FringeBenefitService::parsePeriod((string) $request->validated('period'));

        $outcome = $handler->handle(new CalculateMonthlyVehicleFringeBenefitCommand(
            tenantId: $this->tenantId(),
            period: (string) $request->validated('period'),
            legalEntityId: $request->validated('legal_entity_id'),
            syncPayroll: (bool) $request->validated('sync_payroll', true),
        ));

        return response()->json(['data' => [
            'period' => $outcome['period'],
            'results' => FringeBenefitResource::collection(collect($outcome['results'])->each->load(['vehicle:id,license_plate,make,model', 'employee']))->resolve(),
            'skipped' => $outcome['skipped'],
        ]]);
    }

    #[OA\Post(path: '/api/v1/fleet/fringe-benefits/swiss-vat', operationId: 'registerFleetSwissVatPrivateUse', description: 'Register the VAT contained in the Swiss private share of the year (Eigenverbrauch) as an input tax adjustment of the Swiss VAT return (box 415); repeated calls update the same draft.', summary: 'Register the Swiss VAT of the private share', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'The adjustment', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function registerSwissVat(RegisterSwissVatPrivateUseRequest $request, SwissVatPrivateUseService $service): JsonResponse
    {
        $this->authorize('create', FleetFringeBenefitResult::class);

        return response()->json(['data' => $service->register($this->tenantId(), (int) $request->validated('year'), $request->user()?->id)]);
    }
}
