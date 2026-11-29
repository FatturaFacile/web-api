<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\BillingService;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\BillingProfileRequest;
use Modules\NutritionPractice\Http\Requests\BillingRequest;
use Modules\NutritionPractice\Http\Requests\TransmissionRequest;
use Modules\NutritionPractice\Http\Resources\BillingDocumentResource;
use Modules\NutritionPractice\Http\Resources\BillingProfileResource;
use Modules\NutritionPractice\Models\BillingProfile;
use OpenApi\Attributes as OA;

/**
 * Healthcare billing: the fiscal profile (IT ENPAB / ENPAM, art. 10 n. 18, stamp duty, Sistema TS; CH tariff 590), the bill preview, the invoice through
 * the invoicing engine, the Sistema TS transmission state and the Swiss XML payload.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/billing/profile', operationId: 'nutritionBillingProfileShow', summary: 'Fiscal profile of the practice', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function profile(BillingService $service): JsonResponse
    {
        Gate::authorize('viewAny', BillingProfile::class);

        return $this->successResponse(new BillingProfileResource($service->profile()), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/nutrition/billing/profile', operationId: 'nutritionBillingProfileUpdate', summary: 'Change the fiscal profile (Italy or Switzerland)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function updateProfile(BillingProfileRequest $request, BillingService $service): JsonResponse
    {
        Gate::authorize('update', $service->profile());

        return $this->successResponse(new BillingProfileResource($service->updateProfile($request->validated())), $this->message('profile_saved'));
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/billing/documents', operationId: 'nutritionBillingDocumentsIndex', summary: 'Invoices of a patient with the Sistema TS transmission status', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Documents')])]
    public function documents(string $id, RecordService $records, BillingService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->successResponse(BillingDocumentResource::collection($service->documents($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/billing/preview', operationId: 'nutritionBillingPreview', summary: 'Invoice preview: lines, ENPAB / ENPAM contribution, VAT treatment, stamp duty, Sistema TS or tariff 590 breakdown', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Breakdown')])]
    public function preview(BillingRequest $request, string $id, RecordService $records, BillingService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->successResponse($service->preview($id, $request->validated()), $this->message('billing_previewed'));
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/billing/invoice', operationId: 'nutritionBillingInvoice', summary: 'Generate the healthcare invoice through the invoicing engine (and the Sistema TS expense in Italy)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 201, description: 'Billing document')])]
    public function invoice(BillingRequest $request, string $id, RecordService $records, BillingService $service): JsonResponse
    {
        Gate::authorize('update', $records->find($id));

        return $this->createdResponse(new BillingDocumentResource($service->invoice($id, $request->validated(), $this->userId())), $this->message('invoice_created'));
    }

    #[OA\Post(path: '/api/v1/nutrition/billing/documents/{id}/transmission', operationId: 'nutritionBillingTransmission', summary: 'Record the outcome of the Sistema TS transmission (protocol or rejection)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Billing document')])]
    public function transmission(TransmissionRequest $request, string $id, BillingService $service): JsonResponse
    {
        Gate::authorize('update', $service->document($id));
        $protocol = $request->validated('transmission_protocol');

        return $this->successResponse(new BillingDocumentResource($service->recordTransmission($id, (bool) $request->validated('accepted'), is_string($protocol) ? $protocol : null)), $this->message('transmission_recorded'));
    }

    #[OA\Get(path: '/api/v1/nutrition/billing/documents/{id}/xml', operationId: 'nutritionBillingDocumentXml', summary: 'Swiss tariff 590 medical invoice XML payload of a billing document', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'XML document')])]
    public function xml(string $id, BillingService $service): Response
    {
        $document = $service->document($id);
        Gate::authorize('view', $document);

        if ($document->xml_payload === null) {
            throw NutritionException::because('document_has_no_xml', [], 404);
        }

        return response($document->xml_payload, 200, ['Content-Type' => 'application/xml; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="invoice-'.$document->id.'.xml"']);
    }
}
