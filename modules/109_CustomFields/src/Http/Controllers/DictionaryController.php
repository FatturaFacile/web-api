<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\CustomFields\Application\Print\BlockRegistry;
use Modules\CustomFields\Application\Services\CustomFieldCatalog;
use Modules\CustomFields\Application\Services\CustomFieldQueryFilter;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Application\Services\DefinitionService;
use Modules\CustomFields\Application\Services\ReferenceResolver;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Domain\Formula\FormulaEvaluator;
use Modules\CustomFields\Domain\Rules\ConditionEvaluator;
use Modules\CustomFields\Http\Controllers\Concerns\InteractsWithCustomFields;
use Modules\CustomFields\Http\Requests\FormulaPreviewRequest;
use Modules\CustomFields\Http\Resources\CustomFieldDefinitionResource;
use Modules\CustomFields\Models\CustomFieldDefinition;
use Modules\CustomFields\Models\PrintTemplate;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the module (every text of the CUSTOM_FIELDS group in the language of the request, plus the catalogues: entities with their standard
 * fields, field types, rule operators, formula functions, template blocks and variables), the active definitions of an entity (what a form renders), the
 * formula preview and the entity reference lookup. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithCustomFields;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    private const array FORMULA_FUNCTIONS = ['round', 'ceil', 'floor', 'abs', 'min', 'max', 'sum', 'if', 'coalesce', 'concat', 'days_between', 'upper', 'lower', 'len'];

    #[OA\Get(path: '/api/v1/custom-fields/dictionary', operationId: 'customFieldsDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the custom fields and print template module', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(CustomFieldsDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', CustomFieldDefinition::class);

        $entities = [];

        foreach (CustomFieldEntity::cases() as $entity) {
            $entities[] = ['value' => $entity->value, 'standard_fields' => $entity->standardFields()];
        }

        return $this->successResponse([
            'locale' => $dictionary->language(),
            'texts' => $dictionary->texts(),
            'catalogs' => [
                'entities' => $entities,
                'field_types' => CustomFieldType::values(),
                'reference_targets' => ReferenceResolver::targets(),
                'condition_operators' => ConditionEvaluator::OPERATORS,
                'filter_operators' => CustomFieldQueryFilter::OPERATORS,
                'formula_functions' => self::FORMULA_FUNCTIONS,
                'document_types' => PrintTemplate::DOCUMENT_TYPES,
                'blocks' => BlockRegistry::catalog(),
                'variables' => BlockRegistry::variables(),
                'page_formats' => ['A4', 'A5', 'Letter', 'Legal'],
                'languages' => ['it', 'de', 'fr', 'en'],
            ],
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/custom-fields/forms/{entity}', operationId: 'customFieldsForm', summary: 'Active custom fields and form layout of an entity (what the runtime form renders)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Form')])]
    public function form(string $entity, CustomFieldCatalog $catalog, DefinitionService $definitions): JsonResponse
    {
        Gate::authorize('viewAny', CustomFieldDefinition::class);
        $target = $this->entity($entity);

        return $this->successResponse([
            'entity_type' => $target->value,
            'standard_fields' => $target->standardFields(),
            'fields' => CustomFieldDefinitionResource::collection($catalog->definitions($target)),
            'layout' => $definitions->layout($target),
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/formula/evaluate', operationId: 'customFieldsFormulaEvaluate', summary: 'Evaluate a formula against sample values (formula helper of the form builder)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Result')])]
    public function evaluate(FormulaPreviewRequest $request, FormulaEvaluator $formulas): JsonResponse
    {
        Gate::authorize('viewAny', CustomFieldDefinition::class);

        return $this->successResponse([
            'result' => $formulas->evaluate((string) $request->validated('expression'), (array) ($request->validated('context') ?? [])),
            'variables' => $formulas->variables((string) $request->validated('expression')),
        ], $this->message('formula_evaluated'));
    }

    #[OA\Get(path: '/api/v1/custom-fields/references/{target}', operationId: 'customFieldsReferenceSearch', summary: 'Lookup of the records an entity reference field can point to', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function references(Request $request, string $target, ReferenceResolver $references): JsonResponse
    {
        Gate::authorize('viewAny', CustomFieldDefinition::class);
        abort_unless(in_array($target, ReferenceResolver::targets(), true), 404);

        $term = mb_substr((string) $request->query('q', ''), 0, 100);

        return $this->successResponse($references->search($target, $term, (int) $request->query('limit', 20)), $this->message('listed'));
    }
}
