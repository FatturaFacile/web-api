<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\CustomFields\Application\Services\DefinitionService;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Controllers\Concerns\InteractsWithCustomFields;
use Modules\CustomFields\Http\Requests\ReorderDefinitionsRequest;
use Modules\CustomFields\Http\Requests\SaveCustomFieldDefinitionRequest;
use Modules\CustomFields\Http\Requests\SaveCustomFormLayoutRequest;
use Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource;
use Modules\CustomFields\Models\CustomFieldDefinition;
use Modules\CustomFields\Models\CustomFormLayout;
use OpenApi\Attributes as OA;

/**
 * Custom field definitions of an entity and the layout (tabs, sections, order) of their form. Every change is live for the next request.
 */
final class DefinitionController extends Controller
{
    use ApiResponse;
    use InteractsWithCustomFields;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/custom-fields/definitions', operationId: 'customFieldDefinitionsIndex', summary: 'Custom field definitions (filter by entity_type; with_archived=1 adds the archived ones)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Definitions')])]
    public function index(Request $request): JsonResponse
    {
        Gate::authorize('viewAny', CustomFieldDefinition::class);

        $query = CustomFieldDefinition::query()->orderBy('entity_type')->orderBy('position');

        if ($request->boolean('with_archived')) {
            $query->withTrashed();
        }

        if ($request->filled('entity_type') && CustomFieldEntity::tryFrom((string) $request->query('entity_type')) !== null) {
            $query->where('entity_type', (string) $request->query('entity_type'));
        }

        return $this->successResponse(CustomFieldDefinitionResource::collection($query->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/definitions', operationId: 'customFieldDefinitionsStore', summary: 'Create a custom field', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function store(SaveCustomFieldDefinitionRequest $request, DefinitionService $service): JsonResponse
    {
        Gate::authorize('create', CustomFieldDefinition::class);

        return $this->successResponse(new CustomFieldDefinitionResource($service->create($request->validated())), $this->message('definition_saved'), 201);
    }

    #[OA\Get(path: '/api/v1/custom-fields/definitions/{id}', operationId: 'customFieldDefinitionsShow', summary: 'A custom field', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Definition')])]
    public function show(string $id): JsonResponse
    {
        $definition = CustomFieldDefinition::withTrashed()->findOrFail($id);
        Gate::authorize('view', $definition);

        return $this->successResponse(new CustomFieldDefinitionResource($definition), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/custom-fields/definitions/{id}', operationId: 'customFieldDefinitionsUpdate', summary: 'Update a custom field', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function update(SaveCustomFieldDefinitionRequest $request, string $id, DefinitionService $service): JsonResponse
    {
        $definition = CustomFieldDefinition::query()->findOrFail($id);
        Gate::authorize('update', $definition);

        return $this->successResponse(new CustomFieldDefinitionResource($service->update($definition, $request->validated())), $this->message('definition_saved'));
    }

    #[OA\Delete(path: '/api/v1/custom-fields/definitions/{id}', operationId: 'customFieldDefinitionsDestroy', summary: 'Archive a custom field (its values are kept)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Archived')])]
    public function destroy(string $id, DefinitionService $service): JsonResponse
    {
        $definition = CustomFieldDefinition::query()->findOrFail($id);
        Gate::authorize('delete', $definition);
        $service->archive($definition);

        return $this->successResponse(null, $this->message('definition_archived'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/definitions/{id}/restore', operationId: 'customFieldDefinitionsRestore', summary: 'Restore an archived custom field', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Restored')])]
    public function restore(string $id, DefinitionService $service): JsonResponse
    {
        $definition = CustomFieldDefinition::onlyTrashed()->findOrFail($id);
        Gate::authorize('update', $definition);

        return $this->successResponse(new CustomFieldDefinitionResource($service->restore($definition)), $this->message('definition_restored'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/definitions/reorder', operationId: 'customFieldDefinitionsReorder', summary: 'Reorder the custom fields of an entity (and move them between tabs and sections)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Reordered')])]
    public function reorder(ReorderDefinitionsRequest $request, DefinitionService $service): JsonResponse
    {
        Gate::authorize('create', CustomFieldDefinition::class);

        $service->reorder(CustomFieldEntity::from($request->validated('entity_type')), $request->validated('items'));

        return $this->successResponse(null, $this->message('definition_saved'));
    }

    #[OA\Get(path: '/api/v1/custom-fields/layouts/{entity}', operationId: 'customFormLayoutShow', summary: 'Form layout (tabs, sections, order) of the custom fields of an entity', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Layout')])]
    public function layout(string $entity, DefinitionService $service): JsonResponse
    {
        Gate::authorize('viewAny', CustomFormLayout::class);

        return $this->successResponse(['entity_type' => $entity, 'layout' => $service->layout($this->entity($entity))], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/custom-fields/layouts/{entity}', operationId: 'customFormLayoutUpdate', summary: 'Save the form layout of the custom fields of an entity', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Saved')])]
    public function saveLayout(SaveCustomFormLayoutRequest $request, string $entity, DefinitionService $service): JsonResponse
    {
        Gate::authorize('create', CustomFormLayout::class);
        $service->saveLayout($this->entity($entity), $request->validated('layout'));

        return $this->successResponse(['entity_type' => $entity, 'layout' => $service->layout($this->entity($entity))], $this->message('layout_saved'));
    }
}
