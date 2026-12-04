<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Queries\IpQueries;
use Modules\IntellectualProperty\Domain\Enums\AgreementDirection;
use Modules\IntellectualProperty\Domain\Enums\AgreementStatus;
use Modules\IntellectualProperty\Domain\Enums\AnnuityPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\AwardPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\AwardRegime;
use Modules\IntellectualProperty\Domain\Enums\BillingFrequency;
use Modules\IntellectualProperty\Domain\Enums\DossierStatus;
use Modules\IntellectualProperty\Domain\Enums\Exclusivity;
use Modules\IntellectualProperty\Domain\Enums\FeeType;
use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\InventionCategory;
use Modules\IntellectualProperty\Domain\Enums\IpCurrency;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\IpType;
use Modules\IntellectualProperty\Domain\Enums\JurisdictionOffice;
use Modules\IntellectualProperty\Domain\Enums\OppositionStatus;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Enums\StatementStatus;
use Modules\IntellectualProperty\Domain\Enums\TaxRegime;
use Modules\IntellectualProperty\Domain\Enums\TierMode;
use Modules\IntellectualProperty\Domain\Enums\TrademarkMarkType;
use Modules\IntellectualProperty\Domain\Enums\WithholdingRegime;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Models\IpFamily;
use OpenApi\Attributes as OA;

/**
 * Code lists (the labels live in the translation store), reference parameters and the read models of the portal: dashboard, world coverage map and
 * traceability matrix.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/ip/dictionary', operationId: 'ipDictionary', summary: 'Code lists and reference parameters of the IP module', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(): JsonResponse
    {
        Gate::authorize('viewAny', IpFamily::class);

        $lists = [
            'ip_type' => IpType::values(), 'ip_status' => IpStatus::values(), 'jurisdiction_office' => JurisdictionOffice::values(),
            'opposition_status' => OppositionStatus::values(), 'trademark_mark_type' => TrademarkMarkType::values(), 'fee_type' => FeeType::values(),
            'annuity_payment_status' => AnnuityPaymentStatus::values(), 'currency' => IpCurrency::values(), 'award_regime' => AwardRegime::values(),
            'invention_category' => InventionCategory::values(), 'award_payment_status' => AwardPaymentStatus::values(),
            'agreement_direction' => AgreementDirection::values(), 'exclusivity' => Exclusivity::values(), 'royalty_basis' => RoyaltyBasis::values(),
            'tier_mode' => TierMode::values(), 'billing_frequency' => BillingFrequency::values(), 'guarantee_period' => GuaranteePeriod::values(),
            'withholding_regime' => WithholdingRegime::values(), 'agreement_status' => AgreementStatus::values(), 'statement_status' => StatementStatus::values(),
            'tax_regime' => TaxRegime::values(), 'dossier_status' => DossierStatus::values(),
        ];

        return $this->successResponse([
            'lists' => $lists,
            'nice_classes' => range(1, 45),
            'parameters' => [
                'alert_days' => config('intellectual_property.alert_days'),
                'grace_period_months' => config('intellectual_property.grace_period_months'),
                'withholding' => config('intellectual_property.withholding'),
                'nexus_uplift' => config('intellectual_property.patent_box.nexus_uplift'),
                'ch_max_relief_pct' => config('intellectual_property.patent_box.ch.max_relief_pct'),
                'it_super_deduction_rate' => config('intellectual_property.patent_box.it.super_deduction_rate'),
                'it_recapture_years' => config('intellectual_property.patent_box.it.recapture_years'),
            ],
        ], $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/ip/dashboard', operationId: 'ipDashboard', summary: 'KPIs of the IP portfolio, royalties and Patent Box', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(IpQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', IpFamily::class);

        return $this->successResponse($queries->dashboard(), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/ip/coverage-map', operationId: 'ipCoverageMap', summary: 'Protection status per country / regional code', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Coverage map')])]
    public function coverageMap(IpQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', IpFamily::class);

        return $this->successResponse($queries->coverageMap(), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/ip/traceability', operationId: 'ipTraceability', summary: 'Patent - catalog product - protected revenue traceability matrix', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Traceability')])]
    public function traceability(IpQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', IpFamily::class);

        return $this->successResponse($queries->traceability(), $this->message('listed'));
    }
}
