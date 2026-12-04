<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\OmnichannelMessaging\Application\Queries\ListApprovedTemplatesQuery;
use Modules\OmnichannelMessaging\Application\Services\TemplateService;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use Modules\OmnichannelMessaging\Http\Requests\PreviewTemplateRequest;
use Modules\OmnichannelMessaging\Http\Requests\StoreTemplateRequest;
use Modules\OmnichannelMessaging\Http\Requests\UpdateTemplateRequest;
use Modules\OmnichannelMessaging\Http\Resources\TemplateResource;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;
use OpenApi\Attributes as OA;

/**
 * Message templates: anybody who writes to customers reads them; managers create, edit and approve them.
 */
final class TemplateController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly TemplateService $templates) {}

    #[OA\Get(path: '/api/v1/omnichannel/templates', operationId: 'omnichannelTemplateList', summary: 'Message templates, filtered by account, language, category and approval state', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'Page of templates')])]
    public function index(Request $request, ListApprovedTemplatesQuery $query): JsonResponse
    {
        $page = $query->handle($request->query(), $this->perPage(100));

        return $this->pageResponse($page, TemplateResource::collection($page->getCollection())->resolve());
    }

    #[OA\Post(path: '/api/v1/omnichannel/templates', operationId: 'omnichannelTemplateCreate', summary: 'Create a message template', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 201, description: 'Template created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(StoreTemplateRequest $request): JsonResponse
    {
        return $this->createdResponse(TemplateResource::make($this->templates->create($request->validated(), (string) $request->user()?->id)), __('omnichannel_messages.template_created'));
    }

    #[OA\Get(path: '/api/v1/omnichannel/templates/{id}', operationId: 'omnichannelTemplateShow', summary: 'One message template', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The template'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(TemplateResource::make(ApprovedMessageTemplate::query()->with('account')->findOrFail($id)));
    }

    #[OA\Put(path: '/api/v1/omnichannel/templates/{id}', operationId: 'omnichannelTemplateUpdate', summary: 'Update a message template (changing an approved text sends it back to draft)', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Template updated'), new OA\Response(response: 422, description: 'Validation error')])]
    public function update(UpdateTemplateRequest $request, string $id): JsonResponse
    {
        $template = $this->templates->update(ApprovedMessageTemplate::query()->findOrFail($id), $request->validated(), (string) $request->user()?->id);

        return $this->successResponse(TemplateResource::make($template), __('omnichannel_messages.template_updated'));
    }

    #[OA\Delete(path: '/api/v1/omnichannel/templates/{id}', operationId: 'omnichannelTemplateDelete', summary: 'Delete a message template', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Template deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $this->templates->delete(ApprovedMessageTemplate::query()->findOrFail($id));

        return $this->successResponse(null, __('omnichannel_messages.template_deleted'));
    }

    #[OA\Post(path: '/api/v1/omnichannel/templates/preview', operationId: 'omnichannelTemplatePreview', summary: 'Render a template body with sample values for the live preview', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'rendered_body and buttons')])]
    public function preview(PreviewTemplateRequest $request): JsonResponse
    {
        $template = $request->filled('template_id') ? ApprovedMessageTemplate::query()->findOrFail((string) $request->input('template_id')) : null;
        $body = $template->body_text ?? (string) $request->input('body_text');
        $buttons = $request->has('interactive_buttons') ? (array) $request->input('interactive_buttons') : (array) ($template->interactive_buttons ?? []);

        return $this->successResponse($this->templates->preview($body, (array) $request->input('variables', []), $buttons));
    }
}
