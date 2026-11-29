<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Application\Queries\PortfolioQueries;
use Modules\SolarOm\Domain\Enums\BillingSource;
use Modules\SolarOm\Domain\Enums\CampaignStatus;
use Modules\SolarOm\Domain\Enums\CampaignType;
use Modules\SolarOm\Domain\Enums\CleaningMethod;
use Modules\SolarOm\Domain\Enums\ComplianceStatus;
use Modules\SolarOm\Domain\Enums\ComplianceType;
use Modules\SolarOm\Domain\Enums\Country;
use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Domain\Enums\ElementKind;
use Modules\SolarOm\Domain\Enums\ElementStatus;
use Modules\SolarOm\Domain\Enums\IecClass;
use Modules\SolarOm\Domain\Enums\NodeType;
use Modules\SolarOm\Domain\Enums\PlantType;
use Modules\SolarOm\Domain\Enums\RmaStatus;
use Modules\SolarOm\Domain\Enums\TrackerType;
use Modules\SolarOm\Domain\Enums\WorkOrderPriority;
use Modules\SolarOm\Domain\Enums\WorkOrderStatus;
use Modules\SolarOm\Domain\Enums\WorkOrderType;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use OpenApi\Attributes as OA;

/**
 * The enumerations the screens need and the portfolio control room figures.
 */
final class PortfolioController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(private readonly PortfolioQueries $portfolio) {}

    #[OA\Get(path: '/api/v1/solar-om/lookups', operationId: 'solarOmLookups', summary: 'Enumerations and engineering thresholds', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function lookups(): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse([
            'country' => Country::values(),
            'plant_type' => PlantType::values(),
            'tracker_type' => TrackerType::values(),
            'node_type' => NodeType::values(),
            'element_kind' => ElementKind::values(),
            'element_status' => ElementStatus::values(),
            'defect_type' => DefectType::values(),
            'iec_class' => IecClass::values(),
            'rma_status' => RmaStatus::values(),
            'campaign_type' => CampaignType::values(),
            'cleaning_method' => CleaningMethod::values(),
            'campaign_status' => CampaignStatus::values(),
            'compliance_type' => ComplianceType::values(),
            'compliance_status' => ComplianceStatus::values(),
            'work_order_type' => WorkOrderType::values(),
            'work_order_priority' => WorkOrderPriority::values(),
            'work_order_status' => WorkOrderStatus::values(),
            'billing_source' => BillingSource::values(),
            'thresholds' => [
                'irradiance_threshold_wm2' => (int) config('solar_om.default_irradiance_threshold_wm2'),
                'string_deviation_threshold_pct' => (float) config('solar_om.string_deviation_threshold_pct'),
                'max_water_conductivity_us_cm' => (float) config('solar_om.max_water_conductivity_us_cm'),
                'expiring_soon_days' => (int) config('solar_om.expiring_soon_days'),
                'class_2_min_delta_t' => (float) config('solar_om.thermography.class_2_min_delta_t'),
                'class_3_min_delta_t' => (float) config('solar_om.thermography.class_3_min_delta_t'),
            ],
        ]);
    }

    #[OA\Get(path: '/api/v1/solar-om/portfolio', operationId: 'solarOmPortfolio', summary: 'Portfolio control room: KPIs and plants', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 200, description: 'Portfolio')])]
    public function index(Request $request): JsonResponse
    {
        $this->authorizeRead();
        $filters = [
            'country' => $request->query('country') !== null ? (string) $request->query('country') : null,
            'plant_type' => $request->query('plant_type') !== null ? (string) $request->query('plant_type') : null,
            'sla_status' => $request->query('sla_status') !== null ? (string) $request->query('sla_status') : null,
            'soiling_alert' => $request->boolean('soiling_alert'),
        ];

        return $this->successResponse($this->portfolio->overview($filters, max(1, min(365, (int) $request->query('days', 30)))));
    }
}
