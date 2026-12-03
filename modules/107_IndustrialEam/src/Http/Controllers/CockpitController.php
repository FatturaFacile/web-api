<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialEam\Application\Services\CalendarService;
use Modules\IndustrialEam\Application\Services\CatalogService;
use Modules\IndustrialEam\Application\Services\DashboardService;
use Modules\IndustrialEam\Application\Services\EamDictionary;
use Modules\IndustrialEam\Application\Services\LookupService;
use Modules\IndustrialEam\Http\Controllers\Concerns\InteractsWithEam;
use Modules\IndustrialEam\Http\Requests\CalendarRequest;
use Modules\IndustrialEam\Models\EamAsset;
use OpenApi\Attributes as OA;

/**
 * Cockpit endpoints: the KPI dashboard, the maintenance / production calendar, the dictionary and catalogs of the screens and the pick lists.
 */
final class CockpitController extends Controller
{
    use ApiResponse;
    use InteractsWithEam;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eam/dashboard', operationId: 'eamDashboard', summary: 'KPI cockpit: availability, MTBF, MTTR, breakdowns, overdue plans, critical spares, due inspections, cost alerts', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(DashboardService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        return $this->successResponse($service->summary(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/schedule-calendar', operationId: 'eamCalendar', summary: 'Unified maintenance and production timeline of the work centers', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Calendar')])]
    public function calendar(CalendarRequest $request, CalendarService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        $data = $request->validated();

        return $this->successResponse($service->feed(CarbonImmutable::parse((string) $data['from']), CarbonImmutable::parse((string) $data['to']), $data['work_center_id'] ?? null), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/dictionary', operationId: 'eamDictionary', summary: 'All the texts of the module (labels, messages, ISO 14224, checklists, regulatory texts) in the language of the user', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Texts')])]
    public function dictionary(EamDictionary $dictionary): JsonResponse
    {
        return $this->successResponse(['locale' => $dictionary->language($this->locale()), 'texts' => $dictionary->texts($this->locale())], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/catalogs', operationId: 'eamCatalogs', summary: 'ISO 14224 failure codes, SUVA / EKAS and D.Lgs. 81/08 checklist templates, jurisdictions and enumerations', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Catalogs')])]
    public function catalogs(CatalogService $service): JsonResponse
    {
        return $this->successResponse($service->all($this->locale()), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/lookups/work-centers', operationId: 'eamLookupWorkCenters', summary: 'Work centers of the planning master data', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work centers')])]
    public function workCenters(LookupService $lookups): JsonResponse
    {
        return $this->successResponse($lookups->workCenters(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/lookups/warehouses', operationId: 'eamLookupWarehouses', summary: 'Warehouses', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Warehouses')])]
    public function warehouses(LookupService $lookups): JsonResponse
    {
        return $this->successResponse($lookups->warehouses(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/lookups/suppliers', operationId: 'eamLookupSuppliers', summary: 'External vendors (suppliers)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Suppliers')])]
    public function suppliers(LookupService $lookups): JsonResponse
    {
        return $this->successResponse($lookups->suppliers(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/lookups/items', operationId: 'eamLookupItems', summary: 'Spare part items of the MRO warehouse', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Items')])]
    public function items(LookupService $lookups): JsonResponse
    {
        return $this->successResponse($lookups->items(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/lookups/users', operationId: 'eamLookupUsers', summary: 'Users of the company (technicians, responsibles)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Users')])]
    public function users(LookupService $lookups): JsonResponse
    {
        return $this->successResponse($lookups->users(), $this->message('loaded'));
    }
}
