<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Controllers\Clm;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Contracts\Application\Commands\ManageClauseTemplateCommand;
use Modules\Contracts\Application\Commands\ManageClauseTemplateHandler;
use Modules\Contracts\Application\Queries\GetClauseTemplatesHandler;
use Modules\Contracts\Application\Queries\GetClauseTemplatesQuery;
use Modules\Contracts\Http\Requests\Clm\SaveClmClauseTemplateRequest;
use Modules\Contracts\Http\Resources\Clm\ClmClauseTemplateResource;
use Modules\Contracts\Models\ContractClauseTemplate;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

final class ClmClauseTemplateController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly GetClauseTemplatesHandler $queryHandler,
        private readonly ManageClauseTemplateHandler $commandHandler,
    ) {}

    #[OA\Get(
        path: '/api/v1/clm/clause-templates',
        operationId: 'listClmClauseTemplates',
        summary: 'List CLM clause templates with Art. 1341 onerous indicators',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Clause templates')]
    )]
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', ContractClauseTemplate::class);

        $templates = $this->queryHandler->handle(new GetClauseTemplatesQuery(
            category: $request->query('category') ? (string) $request->query('category') : null,
            governingLaw: $request->query('governing_law') ? (string) $request->query('governing_law') : null,
            isOnerousArt1341: $request->query('is_onerous_art_1341') !== null
                ? filter_var($request->query('is_onerous_art_1341'), FILTER_VALIDATE_BOOLEAN)
                : null,
            search: $request->query('search') ? (string) $request->query('search') : null,
            activeOnly: $request->query('active_only') !== null
                ? filter_var($request->query('active_only'), FILTER_VALIDATE_BOOLEAN)
                : true,
        ));

        return $this->successResponse(ClmClauseTemplateResource::collection($templates), 'Clause templates');
    }

    #[OA\Post(
        path: '/api/v1/clm/clause-templates',
        operationId: 'storeClmClauseTemplate',
        summary: 'Create a tenant CLM clause template',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 201, description: 'Clause template created')]
    )]
    public function store(SaveClmClauseTemplateRequest $request): JsonResponse
    {
        $this->authorize('create', ContractClauseTemplate::class);
        $data = $request->validated();

        $template = $this->commandHandler->handle(new ManageClauseTemplateCommand(
            action: ManageClauseTemplateCommand::ACTION_CREATE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            code: (string) $data['code'],
            category: (string) $data['category'],
            title: (string) $data['title'],
            titleTranslations: $data['title_translations'] ?? null,
            body: (string) $data['body'],
            bodyTranslations: $data['body_translations'] ?? null,
            isOnerousArt1341: (bool) ($data['is_onerous_art_1341'] ?? false),
            governingLaw: (string) ($data['governing_law'] ?? 'CH_OR'),
            isActive: (bool) ($data['is_active'] ?? true),
            sortOrder: (int) ($data['sort_order'] ?? 0),
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmClauseTemplateResource($template), 'Clause template created', Response::HTTP_CREATED);
    }

    #[OA\Put(
        path: '/api/v1/clm/clause-templates/{id}',
        operationId: 'updateClmClauseTemplate',
        summary: 'Update a tenant CLM clause template',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Clause template updated')]
    )]
    public function update(SaveClmClauseTemplateRequest $request, string $id): JsonResponse
    {
        $model = ContractClauseTemplate::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $template = $this->commandHandler->handle(new ManageClauseTemplateCommand(
            action: ManageClauseTemplateCommand::ACTION_UPDATE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            templateId: $id,
            code: $data['code'] ?? null,
            category: $data['category'] ?? null,
            title: $data['title'] ?? null,
            titleTranslations: $data['title_translations'] ?? null,
            body: $data['body'] ?? null,
            bodyTranslations: $data['body_translations'] ?? null,
            isOnerousArt1341: (bool) ($data['is_onerous_art_1341'] ?? $model->is_onerous_art_1341),
            governingLaw: (string) ($data['governing_law'] ?? $model->governing_law->value),
            isActive: (bool) ($data['is_active'] ?? $model->is_active),
            sortOrder: (int) ($data['sort_order'] ?? $model->sort_order),
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmClauseTemplateResource($template), 'Clause template updated');
    }

    #[OA\Delete(
        path: '/api/v1/clm/clause-templates/{id}',
        operationId: 'deleteClmClauseTemplate',
        summary: 'Delete a tenant CLM clause template',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Clause template deleted')]
    )]
    public function destroy(string $id): JsonResponse
    {
        $model = ContractClauseTemplate::query()->findOrFail($id);
        $this->authorize('delete', $model);

        $this->commandHandler->handle(new ManageClauseTemplateCommand(
            action: ManageClauseTemplateCommand::ACTION_DELETE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            templateId: $id,
        ));

        return $this->successResponse(null, 'Clause template deleted');
    }
}
