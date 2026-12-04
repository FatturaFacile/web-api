<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Application\Services\ProvisioningService;
use Modules\WorkshopTireShop\Application\Services\TireShopCatalog;
use Modules\WorkshopTireShop\Application\Services\TireShopDashboard;
use Modules\WorkshopTireShop\Application\Services\TireShopDictionary;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleFacts;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\ActionRequest;
use Modules\WorkshopTireShop\Http\Requests\RegulatoryPreviewRequest;
use Modules\WorkshopTireShop\Models\Vehicle;
use OpenApi\Attributes as OA;

/**
 * Dictionary of the vertical (texts and catalogues), dashboard, company set-up and the live regulatory preview of the vehicle form.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/dictionary', operationId: 'workshopTireShopDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the workshop and tire shop vertical', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(TireShopCatalog $catalog, TireShopDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', Vehicle::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/dashboard', operationId: 'workshopTireShopDashboard', summary: 'Counters: inspections due, deposits, picking queue, open work orders, last campaign', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(TireShopDashboard $dashboard): JsonResponse
    {
        Gate::authorize('viewAny', Vehicle::class);

        return $this->successResponse($dashboard->summary(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/setup/provision', operationId: 'workshopTireShopProvision', summary: 'Create the default bays (mechanic, alignment, tire change) and a sample tire rack; idempotent', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Provisioned')])]
    public function provision(ActionRequest $request, ProvisioningService $provisioning): JsonResponse
    {
        Gate::authorize('create', Vehicle::class);

        return $this->successResponse($provisioning->provision(), $this->message('provisioned'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/regulatory/preview', operationId: 'workshopTireShopRegulatoryPreview', summary: 'Next inspection date and rule of a country, class and first registration, and the parsing of a type approval code', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function regulatoryPreview(RegulatoryPreviewRequest $request, RegulatoryStrategyResolver $resolver, CompanyContext $company): JsonResponse
    {
        Gate::authorize('viewAny', Vehicle::class);

        $data = $request->validated();
        $strategy = $resolver->forCountry((string) $data['country_code'], $company->country());
        $class = VehicleClass::tryFrom((string) ($data['vehicle_class'] ?? '')) ?? VehicleClass::PASSENGER;
        $registration = isset($data['first_registration_date']) ? CarbonImmutable::parse((string) $data['first_registration_date']) : null;
        $due = $strategy->inspectionDue(new VehicleFacts($class, $registration));

        return $this->successResponse([
            'country_code' => $strategy->country()->value,
            'rule_code' => $strategy->inspectionRuleCode($class),
            'rule_label_key' => $strategy->inspectionRuleLabelKey($class),
            'next_inspection_due_date' => $due?->toDateString(),
            'type_approval' => isset($data['type_approval']) ? $strategy->parseTypeApproval((string) $data['type_approval'])->toArray() : null,
        ], $this->message('loaded'));
    }
}
