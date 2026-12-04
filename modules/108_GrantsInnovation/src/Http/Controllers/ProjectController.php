<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GrantsInnovation\Application\Services\InnosuisseExportService;
use Modules\GrantsInnovation\Application\Services\InvoiceComplianceService;
use Modules\GrantsInnovation\Application\Services\ProjectService;
use Modules\GrantsInnovation\Http\Controllers\Concerns\InteractsWithGrants;
use Modules\GrantsInnovation\Http\Requests\LinkPurchaseOrderRequest;
use Modules\GrantsInnovation\Http\Requests\PartnerPaymentRequest;
use Modules\GrantsInnovation\Http\Requests\SaveMilestoneRequest;
use Modules\GrantsInnovation\Http\Requests\SaveProjectRequest;
use Modules\GrantsInnovation\Http\Resources\MilestoneResource;
use Modules\GrantsInnovation\Http\Resources\PartnerPaymentResource;
use Modules\GrantsInnovation\Http\Resources\ProjectResource;
use Modules\GrantsInnovation\Models\InnovationProject;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Subsidised projects with their Innolink milestones, academic partner payments, cash / in-kind balance and the purchase order links.
 */
final class ProjectController extends Controller
{
    use ApiResponse;
    use InteractsWithGrants;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/grants/projects', operationId: 'grantsProjectsIndex', summary: 'Subsidised projects (filters: project_type, status, granting_authority, search)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Projects')])]
    public function index(ProjectService $service): JsonResponse
    {
        Gate::authorize('viewAny', InnovationProject::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), ProjectResource::class);
    }

    #[OA\Post(path: '/api/v1/grants/projects', operationId: 'grantsProjectsStore', summary: 'Create a subsidised project (CUP mandatory for the Italian schemes bound to public funds)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Project')])]
    public function store(SaveProjectRequest $request, ProjectService $service): JsonResponse
    {
        Gate::authorize('create', InnovationProject::class);

        return $this->createdResponse(new ProjectResource($service->create($request->validated(), $this->userId())), $this->message('project_saved'));
    }

    #[OA\Get(path: '/api/v1/grants/projects/{id}', operationId: 'grantsProjectsShow', summary: 'A subsidised project', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Project')])]
    public function show(string $id, ProjectService $service): JsonResponse
    {
        $project = $service->find($id);
        Gate::authorize('view', $project);

        return $this->successResponse(new ProjectResource($project), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/grants/projects/{id}', operationId: 'grantsProjectsUpdate', summary: 'Change a subsidised project', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Project')])]
    public function update(SaveProjectRequest $request, string $id, ProjectService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ProjectResource($service->update($id, $request->validated())), $this->message('project_saved'));
    }

    #[OA\Delete(path: '/api/v1/grants/projects/{id}', operationId: 'grantsProjectsDestroy', summary: 'Delete a project that is not closed', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ProjectService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('project_deleted'));
    }

    #[OA\Get(path: '/api/v1/grants/projects/{id}/balance', operationId: 'grantsProjectsBalance', summary: 'Cash (academic partner) versus in-kind (personnel) contribution balance of the project', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Balance')])]
    public function balance(string $id, ProjectService $service): JsonResponse
    {
        $project = $service->find($id);
        Gate::authorize('view', $project);

        return $this->successResponse($service->contributionBalance($project), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/grants/projects/{id}/innosuisse-export', operationId: 'grantsProjectsInnosuisseExport', summary: 'Innosuisse cost statement for the final report (format=json or csv): signed and intact timesheets, totals by role and month, milestones, partner payments', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Statement or CSV file')])]
    public function innosuisseExport(string $id, InnosuisseExportService $export, ProjectService $service): JsonResponse|Response
    {
        Gate::authorize('view', $service->find($id));

        if (request()->query('format') === 'csv') {
            $file = $export->csv($id);

            return response($file['content'], 200, ['Content-Type' => 'text/csv; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"']);
        }

        return $this->successResponse($export->statement($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/grants/projects/{id}/milestones', operationId: 'grantsMilestonesIndex', summary: 'Innolink milestones with the cash paid to the partners', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Milestones')])]
    public function milestones(string $id, ProjectService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->milestones($id), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/grants/projects/{id}/milestones', operationId: 'grantsMilestonesStore', summary: 'Add an Innolink milestone budget', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Milestone')])]
    public function storeMilestone(SaveMilestoneRequest $request, string $id, ProjectService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->createdResponse(new MilestoneResource($service->saveMilestone($id, $request->validated())), $this->message('milestone_saved'));
    }

    #[OA\Put(path: '/api/v1/grants/projects/{id}/milestones/{milestoneId}', operationId: 'grantsMilestonesUpdate', summary: 'Change an Innolink milestone', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Milestone')])]
    public function updateMilestone(SaveMilestoneRequest $request, string $id, string $milestoneId, ProjectService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MilestoneResource($service->saveMilestone($id, $request->validated(), $milestoneId)), $this->message('milestone_saved'));
    }

    #[OA\Get(path: '/api/v1/grants/projects/{id}/partner-payments', operationId: 'grantsPartnerPaymentsIndex', summary: 'Cash payments to the academic research partners (ETH, EPFL, SUPSI, ZHAW)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Payments')])]
    public function partnerPayments(string $id, ProjectService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse(PartnerPaymentResource::collection($service->partnerPayments($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/grants/projects/{id}/partner-payments', operationId: 'grantsPartnerPaymentsStore', summary: 'Register a cash payment to an academic partner (Swiss projects)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Payment')])]
    public function storePartnerPayment(PartnerPaymentRequest $request, string $id, ProjectService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->createdResponse(new PartnerPaymentResource($service->addPartnerPayment($id, $request->validated(), $this->userId())), $this->message('payment_saved'));
    }

    #[OA\Post(path: '/api/v1/grants/projects/{id}/purchase-orders', operationId: 'grantsProjectsLinkPurchaseOrder', summary: 'Link a purchase order to the project: the order carries its CUP and statutory clause', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Link')])]
    public function linkPurchaseOrder(LinkPurchaseOrderRequest $request, string $id, ProjectService $projects, InvoiceComplianceService $service): JsonResponse
    {
        Gate::authorize('update', $projects->find($id));
        $link = $service->linkPurchaseOrder($id, (string) $request->validated('purchase_order_id'));

        return $this->createdResponse(['id' => (string) $link->id, 'project_id' => (string) $link->project_id, 'purchase_order_id' => (string) $link->purchase_order_id], $this->message('order_linked'));
    }

    #[OA\Get(path: '/api/v1/grants/purchase-orders/{id}/annotation', operationId: 'grantsPurchaseOrderAnnotation', summary: 'CUP and statutory clause to print on a purchase order linked to a subsidised project (null when not linked)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Annotation')])]
    public function annotation(string $id, InvoiceComplianceService $service): JsonResponse
    {
        Gate::authorize('viewAny', InnovationProject::class);

        return $this->successResponse($service->annotation($id), $this->message('loaded'));
    }
}
