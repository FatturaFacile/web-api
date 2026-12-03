<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\OutpatientSurgeryClinic\Application\Commands\GenerateExportCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\InvoiceClaimsCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\SplitBillingCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\GenerateExportHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\InvoiceClaimsHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\SplitBillingHandler;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Http\Controllers\Concerns\InteractsWithClinic;
use Modules\OutpatientSurgeryClinic\Http\Requests\BillingProfileRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\ExportRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\InvoiceClaimsRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\SplitBillingRequest;
use Modules\OutpatientSurgeryClinic\Http\Resources\BillingProfileResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\ClaimResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicBillingProfile;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use OpenApi\Attributes as OA;

/**
 * Multi-payer billing of the episode: the split between insurers and the patient (preview and save), the invoices, the regulatory flows (MediData,
 * Sistema TS, SDO / ASA) and the identifiers of the structure.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithClinic;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/surgery-clinic/billing/profile', operationId: 'surgeryClinicBillingProfile', summary: 'Identifiers of the structure (ZSR, GLN, canton, structure code)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function profile(): JsonResponse
    {
        Gate::authorize('viewAny', ClinicBillingProfile::class);

        return $this->successResponse(new BillingProfileResource($this->profileModel()), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/surgery-clinic/billing/profile', operationId: 'surgeryClinicBillingProfileUpdate', summary: 'Change the identifiers of the structure', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function updateProfile(BillingProfileRequest $request): JsonResponse
    {
        $profile = $this->profileModel();
        Gate::authorize('update', $profile);
        $profile->update($request->validated());

        return $this->successResponse(new BillingProfileResource($profile->refresh()), $this->message('profile_saved'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/procedures/{id}/claims', operationId: 'surgeryClinicClaimsIndex', summary: 'Claims of the episode (insurers and patient)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Claims')])]
    public function claims(string $id, ProcedureFinder $finder): JsonResponse
    {
        Gate::authorize('view', $finder->find($id));

        return $this->successResponse(ClaimResource::collection(ClinicInsuranceClaim::query()->where('surgical_procedure_id', $id)->orderBy('sequence')->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/billing/preview', operationId: 'surgeryClinicBillingPreview', summary: 'Real-time breakdown of the episode between insurers (quota, deductible, co-pay, ceiling) and the patient', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Breakdown')])]
    public function preview(SplitBillingRequest $request, string $id, ProcedureFinder $finder, SplitBillingHandler $handler): JsonResponse
    {
        Gate::authorize('view', $finder->find($id));

        return $this->successResponse($handler->handle(new SplitBillingCommand($id, $request->validated('payers'), false)), $this->message('billing_previewed'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/billing/split', operationId: 'surgeryClinicBillingSplit', summary: 'Save the split of the episode as draft claims', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Claims')])]
    public function split(SplitBillingRequest $request, string $id, ProcedureFinder $finder, SplitBillingHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        return $this->createdResponse($handler->handle(new SplitBillingCommand($id, $request->validated('payers'), true)), $this->message('claims_split'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/billing/invoice', operationId: 'surgeryClinicBillingInvoice', summary: 'Create the invoices of the claims of a completed episode', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Claims')])]
    public function invoice(InvoiceClaimsRequest $request, string $id, ProcedureFinder $finder, InvoiceClaimsHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $claims = $handler->handle(new InvoiceClaimsCommand($id, (array) ($request->validated('payer_contacts') ?? []), $this->userId()));

        return $this->createdResponse(ClaimResource::collection($claims), $this->message('claims_invoiced'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/billing/export', operationId: 'surgeryClinicBillingExport', summary: 'Generate the MediData, Sistema TS or SDO / ASA flow of the episode', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Flow files')])]
    public function export(ExportRequest $request, string $id, ProcedureFinder $finder, GenerateExportHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $data = $request->validated();
        $flow = (string) $data['flow'];
        unset($data['flow']);

        return $this->successResponse($handler->handle(new GenerateExportCommand($id, $flow, $data)), $this->message('export_generated'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/claims/{id}/payload', operationId: 'surgeryClinicClaimPayload', summary: 'Download the stored regulatory payload of a claim', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'XML payload')])]
    public function payload(string $id, ClinicalAuditTrail $audit): Response
    {
        $claim = ClinicInsuranceClaim::query()->findOrFail($id);
        Gate::authorize('view', $claim);

        if ($claim->xml_payload === null) {
            abort(404);
        }

        $audit->event('EXPORT_DOWNLOADED', $claim, ['flow' => $claim->flow_type?->value]);

        return response($claim->xml_payload, 200, ['Content-Type' => 'application/xml; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="claim-'.$claim->sequence.'.xml"']);
    }

    private function profileModel(): ClinicBillingProfile
    {
        return ClinicBillingProfile::query()->first() ?? ClinicBillingProfile::query()->create(['tenant_id' => (string) app(TenantContext::class)->getTenantId()]);
    }
}
