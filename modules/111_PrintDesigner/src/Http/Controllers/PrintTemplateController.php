<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrintDesigner\Application\Commands\SaveAndValidatePrintTemplateCommand;
use Modules\PrintDesigner\Application\Handlers\SaveAndValidatePrintTemplateHandler;
use Modules\PrintDesigner\Application\Queries\GetPrintTemplateDetailQuery;
use Modules\PrintDesigner\Application\Queries\GetPrintTemplatesQuery;
use Modules\PrintDesigner\Application\Services\BindingFieldTree;
use Modules\PrintDesigner\Application\Services\TemplateLifecycleService;
use Modules\PrintDesigner\Application\Services\TemplateValidationService;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Support\Violation;
use Modules\PrintDesigner\Http\Controllers\Concerns\InteractsWithPrintDesigner;
use Modules\PrintDesigner\Http\Requests\SaveTemplateRequest;
use Modules\PrintDesigner\Http\Requests\TemplateFilterRequest;
use Modules\PrintDesigner\Http\Resources\BindingFieldResource;
use Modules\PrintDesigner\Http\Resources\TemplateDetailResource;
use Modules\PrintDesigner\Http\Resources\TemplateSummaryResource;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\TemplateDataBindingField;
use OpenApi\Attributes as OA;

/**
 * Print templates: list, detail with zones and history, save with compliance validation, default switching, duplication and the binding field tree.
 */
final class PrintTemplateController extends Controller
{
    use ApiResponse;
    use InteractsWithPrintDesigner;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/print-templates', operationId: 'printTemplatesIndex', summary: 'Print templates of the tenant and the system templates', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Templates')])]
    public function index(TemplateFilterRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', PrintDocumentTemplate::class);

        $filters = $request->validated();
        $page = (new GetPrintTemplatesQuery(
            isset($filters['document_type']) ? DocumentType::from($filters['document_type']) : null,
            isset($filters['page_size']) ? PageSize::from($filters['page_size']) : null,
            $filters['search'] ?? null,
            (int) ($filters['page'] ?? 1),
            (int) ($filters['per_page'] ?? 25),
        ))->handle();

        return $this->successResponse(TemplateSummaryResource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    #[OA\Get(path: '/api/v1/print-templates/binding-fields', operationId: 'printTemplatesBindingFields', summary: 'Tree of the data-binding fields of a document type', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Binding field categories')])]
    public function bindingFields(TemplateFilterRequest $request, BindingFieldTree $tree): JsonResponse
    {
        Gate::authorize('viewAny', PrintDocumentTemplate::class);

        $type = $request->validated('document_type');
        $categories = array_map(static fn (array $category): array => [
            'key' => $category['key'],
            'translation_key' => $category['translation_key'],
            'children' => BindingFieldResource::collection($category['children']),
        ], $tree->forDocumentType($type === null ? null : DocumentType::from($type)));

        return $this->successResponse($categories, $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/print-templates', operationId: 'printTemplatesStore', summary: 'Create a print template (validated against the layout and compliance rules)', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 201, description: 'Template'), new OA\Response(response: 422, description: 'Layout not compliant')])]
    public function store(SaveTemplateRequest $request, SaveAndValidatePrintTemplateHandler $handler, TemplateValidationService $validation): JsonResponse
    {
        Gate::authorize('create', PrintDocumentTemplate::class);

        $draft = TemplateDraft::fromArray($request->validated());
        $template = $handler->handle(new SaveAndValidatePrintTemplateCommand(null, $draft, $this->userId()));

        return $this->createdResponse($this->detail($template, $validation), $this->message('template_saved'));
    }

    #[OA\Get(path: '/api/v1/print-templates/{id}', operationId: 'printTemplatesShow', summary: 'A template with its protected zones, version history and binding fields', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Template')])]
    public function show(string $id, BindingFieldTree $tree, TemplateValidationService $validation): JsonResponse
    {
        $result = (new GetPrintTemplateDetailQuery($id))->handle($tree);
        Gate::authorize('view', $result['template']);

        return $this->successResponse($this->detail($result['template'], $validation, $result['binding_fields']), $this->message('shown'));
    }

    #[OA\Put(path: '/api/v1/print-templates/{id}', operationId: 'printTemplatesUpdate', summary: 'Save a template as a new version', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Template'), new OA\Response(response: 422, description: 'Layout not compliant')])]
    public function update(SaveTemplateRequest $request, string $id, TemplateLifecycleService $lifecycle, SaveAndValidatePrintTemplateHandler $handler, TemplateValidationService $validation): JsonResponse
    {
        Gate::authorize('update', $lifecycle->find($id));

        $template = $handler->handle(new SaveAndValidatePrintTemplateCommand($id, TemplateDraft::fromArray($request->validated()), $this->userId()));

        return $this->successResponse($this->detail($template, $validation), $this->message('template_saved'));
    }

    #[OA\Delete(path: '/api/v1/print-templates/{id}', operationId: 'printTemplatesDestroy', summary: 'Delete a template of the tenant', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, TemplateLifecycleService $lifecycle): JsonResponse
    {
        $template = $lifecycle->find($id);
        Gate::authorize('delete', $template);
        $lifecycle->delete($template);

        return $this->successResponse(null, $this->message('template_deleted'));
    }

    #[OA\Post(path: '/api/v1/print-templates/{id}/set-default', operationId: 'printTemplatesSetDefault', summary: 'Make a template the default of its document type (atomic switch)', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Template')])]
    public function setDefault(string $id, TemplateLifecycleService $lifecycle, TemplateValidationService $validation): JsonResponse
    {
        $template = $lifecycle->find($id);
        Gate::authorize('update', $template);

        return $this->successResponse($this->detail($lifecycle->setDefault($template), $validation), $this->message('default_set'));
    }

    #[OA\Post(path: '/api/v1/print-templates/{id}/duplicate', operationId: 'printTemplatesDuplicate', summary: 'Copy a template (also a system template) into the tenant', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 201, description: 'Template')])]
    public function duplicate(string $id, TemplateLifecycleService $lifecycle, SaveAndValidatePrintTemplateHandler $handler, TemplateValidationService $validation): JsonResponse
    {
        $source = $lifecycle->find($id);
        Gate::authorize('create', PrintDocumentTemplate::class);

        $copy = $handler->handle(new SaveAndValidatePrintTemplateCommand(null, $lifecycle->copyOf($source), $this->userId()));

        return $this->createdResponse($this->detail($copy, $validation), $this->message('template_saved'));
    }

    #[OA\Post(path: '/api/v1/print-templates/validate', operationId: 'printTemplatesValidate', summary: 'Validate a draft layout without storing it', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Violations and compliance badges')])]
    public function validateDraft(SaveTemplateRequest $request, TemplateValidationService $validation): JsonResponse
    {
        Gate::authorize('create', PrintDocumentTemplate::class);

        $result = $validation->inspect(TemplateDraft::fromArray($request->validated()));
        $localise = static function (Violation $violation): array {
            $data = $violation->toArray();
            $data['message'] = __('print_designer.violations.'.$violation->code, array_map('strval', array_filter($violation->params, 'is_scalar')));

            return $data;
        };

        return $this->successResponse([
            'valid' => $result['valid'],
            'violations' => array_map($localise, $result['violations']),
            'warnings' => array_map($localise, $result['warnings']),
            'compliance' => $result['compliance'],
        ], $this->message($result['valid'] ? 'layout_valid' : 'layout_invalid'));
    }

    /**
     * @param  list<array{key: string, translation_key: string, children: list<TemplateDataBindingField>}>|null  $bindingFields
     */
    private function detail(PrintDocumentTemplate $template, TemplateValidationService $validation, ?array $bindingFields = null): TemplateDetailResource
    {
        $template->loadMissing(['zones', 'versions']);
        $compliance = $validation->inspect(TemplateDraft::fromTemplate($template))['compliance'];

        return new TemplateDetailResource($template, $compliance, $bindingFields);
    }
}
