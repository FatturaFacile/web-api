<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\CorporateGroup\Models\Company;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Enums\EbillNetwork;
use Modules\PagoPaEbillHub\Domain\Enums\FallbackChannel;
use Modules\PagoPaEbillHub\Domain\Enums\FdrStatus;
use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Enums\HubTransmissionStatus;
use Modules\PagoPaEbillHub\Domain\Enums\InstallmentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaProvider;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaTransport;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\SplitKind;
use Modules\PagoPaEbillHub\Domain\Enums\SubscriptionStatus;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\SwissEbill\Domain\Enums\EbillProvider;
use OpenApi\Attributes as OA;

/**
 * The enumerations and the companies the hub forms need. The labels are translation keys of the frontend dictionary (PAGOPA.V.*, EBILL_HUB.V.*).
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/pagopa/dictionary', operationId: 'pagopaDictionary', summary: 'Enumerations of the pagoPA hub', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function pagopa(): JsonResponse
    {
        return $this->successResponse([
            'aux_digits' => AuxDigit::values(),
            'gpd_statuses' => GpdSyncStatus::values(),
            'payment_statuses' => PaymentStatus::values(),
            'fdr_statuses' => FdrStatus::values(),
            'installment_statuses' => InstallmentStatus::values(),
            'transports' => PagoPaTransport::values(),
            'providers' => PagoPaProvider::values(),
            'split_kinds' => SplitKind::values(),
            'companies' => $this->companies(),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal/ebill/dictionary', operationId: 'ebillHubDictionary', summary: 'Enumerations of the eBill hub', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function ebill(): JsonResponse
    {
        return $this->successResponse([
            'networks' => EbillNetwork::values(),
            'fallback_channels' => FallbackChannel::values(),
            'subscription_statuses' => SubscriptionStatus::values(),
            'transmission_statuses' => HubTransmissionStatus::values(),
            'providers' => EbillProvider::values(),
            'companies' => $this->companies(),
        ], $this->message('loaded'));
    }

    /**
     * @return list<array{id: string, legal_name: string}>
     */
    private function companies(): array
    {
        return Company::query()->where('is_active', true)->orderBy('legal_name')->get(['id', 'legal_name'])
            ->map(static fn (Company $company): array => ['id' => (string) $company->id, 'legal_name' => (string) $company->legal_name])->all();
    }
}
