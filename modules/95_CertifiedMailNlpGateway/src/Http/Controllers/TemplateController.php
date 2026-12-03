<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CertifiedMailNlpGateway\Application\Services\TemplateService;
use Modules\CertifiedMailNlpGateway\Http\Controllers\Concerns\InteractsWithCertifiedMail;
use Modules\CertifiedMailNlpGateway\Http\Requests\RenderTemplateRequest;
use Modules\CertifiedMailNlpGateway\Http\Requests\SaveTemplateRequest;
use Modules\CertifiedMailNlpGateway\Http\Resources\TemplateResource;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReplyTemplate;
use OpenApi\Attributes as OA;

/**
 * Pre-approved reply templates per jurisdiction and language.
 */
final class TemplateController extends Controller
{
    use ApiResponse;
    use InteractsWithCertifiedMail;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/certified-mail/reply-templates', operationId: 'certifiedMailTemplatesIndex', summary: 'Reply templates (filter by jurisdiction, locale, category)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Templates')])]
    public function index(TemplateService $service): JsonResponse
    {
        Gate::authorize('viewAny', CertifiedReplyTemplate::class);

        return $this->successResponse(TemplateResource::collection($service->list($this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/reply-templates', operationId: 'certifiedMailTemplatesStore', summary: 'Add a reply template of the company', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 201, description: 'Template')])]
    public function store(SaveTemplateRequest $request, TemplateService $service): JsonResponse
    {
        Gate::authorize('create', CertifiedReplyTemplate::class);

        return $this->createdResponse(new TemplateResource($service->create($request->validated())), $this->message('template_saved'));
    }

    #[OA\Put(path: '/api/v1/certified-mail/reply-templates/{id}', operationId: 'certifiedMailTemplatesUpdate', summary: 'Change a reply template of the company (system templates are read-only)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Template')])]
    public function update(SaveTemplateRequest $request, string $id, TemplateService $service): JsonResponse
    {
        Gate::authorize('update', $service->editable($id));

        return $this->successResponse(new TemplateResource($service->update($id, $request->validated())), $this->message('template_saved'));
    }

    #[OA\Delete(path: '/api/v1/certified-mail/reply-templates/{id}', operationId: 'certifiedMailTemplatesDestroy', summary: 'Remove a reply template of the company', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, TemplateService $service): JsonResponse
    {
        Gate::authorize('delete', $service->editable($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('template_deleted'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/reply-templates/{id}/render', operationId: 'certifiedMailTemplatesRender', summary: 'Render a template with the variables of a message', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Subject and body')])]
    public function render(RenderTemplateRequest $request, string $id, TemplateService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->render($id, (string) $request->validated('message_id')), $this->message('loaded'));
    }
}
