<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Support\Carbon;
use Modules\Fleet\Exceptions\FleetFiscalException;
use Modules\Fleet\Fiscal\Data\FleetFiscalProfile;
use Modules\Fleet\Fiscal\Data\FringePeriod;
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;
use Modules\Fleet\Fiscal\FleetFiscalStrategyResolver;
use Modules\Fleet\Http\Controllers\Concerns\InteractsWithFleet;
use Modules\Fleet\Http\Requests\AciTariffRequest;
use Modules\Fleet\Http\Requests\FleetFiscalPreviewRequest;
use Modules\Fleet\Http\Resources\AciTariffResource;
use Modules\Fleet\Models\FleetAciTariff;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Services\AciTariffResolver;
use OpenApi\Attributes as OA;

/**
 * Fiscal rules of the fleet: the live preview of the fringe benefit and of the deductibility, and the ACI tariff table.
 */
final class FiscalController extends Controller
{
    use InteractsWithFleet;

    public function __construct(private readonly FleetFiscalStrategyResolver $strategies, private readonly AciTariffResolver $tariffs) {}

    #[OA\Post(path: '/api/v1/fleet/fiscal/preview', operationId: 'previewFleetFiscal', description: 'Monthly fringe benefit (IT: ACI tariff x 15,000 km by powertrain or CO2 bracket; CH: 0.9% per month, minimum CHF 150) and VAT / cost deductibility of a vehicle as typed in the form. Nothing is saved.', summary: 'Preview the fiscal treatment of a vehicle', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Preview', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function preview(FleetFiscalPreviewRequest $request): JsonResponse
    {
        $this->authorize('viewAny', FleetVehicle::class);
        $data = $request->validated();
        $jurisdiction = FiscalJurisdiction::from((string) $data['fiscal_jurisdiction']);
        $powertrain = PowertrainType::from((string) $data['powertrain_type']);
        $period = $data['period'] ?? Carbon::today()->format('Y-m');
        [$year, $month] = [(int) substr($period, 0, 4), (int) substr($period, 5, 2)];
        $start = Carbon::create($year, $month, 1)->startOfDay();
        $tariff = isset($data['aci_annual_tariff_per_km']) ? (string) $data['aci_annual_tariff_per_km'] : null;

        if ($tariff === null && $jurisdiction === FiscalJurisdiction::Italy) {
            $tariff = $this->tariffs->lookup($this->tenantId(), (string) ($data['make'] ?? ''), $data['model'] ?? null, $powertrain->value, $year)?->tariff_per_km;
        }

        $profile = new FleetFiscalProfile(
            jurisdiction: $jurisdiction,
            powertrain: $powertrain,
            acquisition: AcquisitionType::tryFrom((string) ($data['acquisition_type'] ?? '')) ?? AcquisitionType::OwnedFixedAsset,
            usage: UsageClassification::from((string) $data['usage_classification']),
            co2GramsPerKm: isset($data['co2_emissions_g_per_km']) ? (int) $data['co2_emissions_g_per_km'] : null,
            aciTariffPerKm: $tariff,
            priceGross: isset($data['purchase_or_catalog_price_gross']) ? (string) $data['purchase_or_catalog_price_gross'] : null,
            priceNetVat: isset($data['purchase_price_net_vat']) ? (string) $data['purchase_price_net_vat'] : null,
            assignmentDate: isset($data['assignment_date']) ? Carbon::parse((string) $data['assignment_date']) : null,
            registrationDate: isset($data['registration_date']) ? Carbon::parse((string) $data['registration_date']) : null,
            currency: $jurisdiction === FiscalJurisdiction::Switzerland ? 'CHF' : 'EUR',
        );
        $strategy = $this->strategies->for($jurisdiction);
        $days = (int) $start->daysInMonth;
        $fringe = null;
        $error = null;

        try {
            $fringe = $strategy->monthlyFringeBenefit($profile, new FringePeriod($year, $month, min($days, (int) ($data['assigned_days'] ?? $days)), $days, $profile->assignmentDate), (string) ($data['employee_monthly_withholding_gross'] ?? '0'))->toArray();
        } catch (FleetFiscalException $exception) {
            $error = ['reason' => $exception->reason, 'message' => $exception->getMessage()];
        }

        $sample = null;

        if (isset($data['expense_category'], $data['net_amount'])) {
            $sample = $strategy->expenseDeductibility($profile, ExpenseCategory::from((string) $data['expense_category']), (string) $data['net_amount'], (string) ($data['vat_amount'] ?? '0'), $start)->toArray();
        }

        return response()->json(['data' => [
            'period' => $period,
            'jurisdiction' => $jurisdiction->value,
            'aci_tariff_per_km' => $tariff,
            'fringe_benefit' => $fringe,
            'fringe_benefit_error' => $error,
            'deductibility' => $strategy->deductibilityPercents($profile),
            'expense_sample' => $sample,
        ]]);
    }

    #[OA\Get(path: '/api/v1/fleet/aci-tariffs', operationId: 'listFleetAciTariffs', description: 'ACI tariffs (cost per km): the shared reference rows and the rows of the company. Filters: powertrain_type, make.', summary: 'List ACI tariffs', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Tariffs', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
    ])]
    public function tariffs(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', FleetAciTariff::class);
        $filters = $request->validate(['powertrain_type' => ['nullable', 'string', 'max:10'], 'make' => ['nullable', 'string', 'max:80']]);

        return AciTariffResource::collection(
            FleetAciTariff::query()
                ->when(isset($filters['powertrain_type']), static fn ($query) => $query->where('powertrain_type', $filters['powertrain_type']))
                ->when(isset($filters['make']), static fn ($query) => $query->where('make', $filters['make']))
                ->orderBy('make')->orderBy('model')->orderByDesc('tariff_year')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/fleet/aci-tariffs', operationId: 'storeFleetAciTariff', description: 'Record an ACI tariff of the company; it wins over the shared reference rows.', summary: 'Create an ACI tariff', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], responses: [
        new OA\Response(response: 201, description: 'Tariff created', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function storeTariff(AciTariffRequest $request): JsonResponse
    {
        $this->authorize('create', FleetAciTariff::class);

        return (new AciTariffResource(FleetAciTariff::create([...$request->validated(), 'tenant_id' => $this->tenantId()])->refresh()))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Delete(path: '/api/v1/fleet/aci-tariffs/{id}', operationId: 'deleteFleetAciTariff', description: 'Delete a tariff of the company (the shared reference rows cannot be deleted).', summary: 'Delete an ACI tariff', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 204, description: 'Tariff deleted'),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
    ])]
    public function destroyTariff(string $id): Response
    {
        $tariff = FleetAciTariff::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('delete', $tariff);
        $tariff->delete();

        return response()->noContent();
    }
}
