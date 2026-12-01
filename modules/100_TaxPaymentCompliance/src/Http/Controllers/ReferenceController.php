<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TaxPaymentCompliance\Application\Handlers\GetAdeTaxCodesCatalogHandler;
use Modules\TaxPaymentCompliance\Application\Queries\GetAdeTaxCodesCatalogQuery;
use Modules\TaxPaymentCompliance\Application\Services\TaxpayerProfileService;
use Modules\TaxPaymentCompliance\Http\Controllers\Concerns\InteractsWithTaxPayments;
use Modules\TaxPaymentCompliance\Http\Requests\SaveTaxpayerProfileRequest;
use Modules\TaxPaymentCompliance\Http\Requests\TaxCodeSearchRequest;
use Modules\TaxPaymentCompliance\Http\Resources\TaxCodeResource;
use Modules\TaxPaymentCompliance\Http\Resources\TaxpayerProfileResource;
use Modules\TaxPaymentCompliance\Models\LegalInterestRate;
use Modules\TaxPaymentCompliance\Models\TaxCode;
use Modules\TaxPaymentCompliance\Models\TaxpayerProfile;
use OpenApi\Attributes as OA;

/**
 * Reference data (codici tributo, legal interest rates) and the fiscal profile of the company.
 */
final class ReferenceController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxPayments;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-payments/tax-codes', operationId: 'taxPaymentsTaxCodes', summary: 'Catalogue of the codici tributo with the compilation rules', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Codici tributo')])]
    public function taxCodes(TaxCodeSearchRequest $request, GetAdeTaxCodesCatalogHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TaxCode::class);
        $data = $request->validated();

        return $this->successResponse(TaxCodeResource::collection($handler->handle(new GetAdeTaxCodesCatalogQuery($data['search'] ?? null, $data['section'] ?? null, $data['group'] ?? null))), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/legal-interest-rates', operationId: 'taxPaymentsLegalRates', summary: 'Historical statutory legal interest rates', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Rates')])]
    public function legalRates(): JsonResponse
    {
        Gate::authorize('viewAny', LegalInterestRate::class);

        return $this->successResponse(LegalInterestRate::query()->orderByDesc('valid_from')->get()->map(static fn (LegalInterestRate $rate): array => [
            'valid_from' => $rate->valid_from?->toDateString(), 'valid_to' => $rate->valid_to?->toDateString(), 'annual_percent' => $rate->annual_percent, 'legal_reference' => $rate->legal_reference,
        ])->values()->all(), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/profile', operationId: 'taxPaymentsProfileShow', summary: 'Fiscal profile of the company', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function profile(TaxpayerProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', TaxpayerProfile::class);

        return $this->successResponse(new TaxpayerProfileResource($service->current()), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/tax-payments/profile', operationId: 'taxPaymentsProfileUpdate', summary: 'Change the fiscal profile of the company', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function updateProfile(SaveTaxpayerProfileRequest $request, TaxpayerProfileService $service): JsonResponse
    {
        Gate::authorize('create', TaxpayerProfile::class);

        return $this->successResponse(new TaxpayerProfileResource($service->save($request->validated(), $this->userId())), $this->message('profile_saved'));
    }
}
