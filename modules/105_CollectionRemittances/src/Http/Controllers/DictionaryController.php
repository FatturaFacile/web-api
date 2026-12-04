<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\CreditFacilityType;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\MandateStatus;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Enums\RiskStatus;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\CollectionRemittances\Domain\Enums\TrafficLight;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Http\Controllers\Concerns\InteractsWithCollections;
use Modules\CollectionRemittances\Models\ReturnReasonCode;
use OpenApi\Attributes as OA;

/**
 * Value lists of the module: the enums, the batch types of the country of the company and the return reason catalogue. The labels of every value are
 * the `collections.*` translations served with the frontend dictionary.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithCollections;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/collection-remittances/dictionary', operationId: 'collectionDictionary', summary: 'Enums, batch types of the country and reason codes', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(TenantContext $tenant, BankingCollectionStrategyResolver $resolver): JsonResponse
    {
        $country = (string) ($tenant->getTenant()?->country ?? 'IT');

        return $this->successResponse([
            'country' => $country,
            'batch_types' => array_map(static fn (BatchType $type): string => $type->value, $resolver->typesFor($country)),
            'scheme_types' => SchemeType::values(),
            'sequence_types' => MandateSequenceType::values(),
            'mandate_statuses' => MandateStatus::values(),
            'facility_types' => CreditFacilityType::values(),
            'accounting_modes' => AccountingMode::values(),
            'batch_statuses' => BatchStatus::values(),
            'item_statuses' => ItemStatus::values(),
            'return_types' => ReturnType::values(),
            'r_transactions' => RTransaction::values(),
            'risk_statuses' => RiskStatus::values(),
            'traffic_lights' => TrafficLight::values(),
            'return_formats' => $country === 'CH' || $country === 'LI' ? ['lsv', 'camt054', 'pain002'] : ['cbi', 'camt054', 'pain002'],
            'reason_codes' => ReturnReasonCode::query()->orderBy('source')->orderBy('code')->get(['code', 'source', 'iso_equivalent', 'label_key', 'is_customer_fault', 'is_retryable'])->all(),
        ], $this->message('loaded'));
    }
}
