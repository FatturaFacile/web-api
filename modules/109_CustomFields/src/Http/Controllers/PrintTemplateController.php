<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Pdf\DocumentPdfService;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\CustomFields\Application\Print\DocumentDataBuilder;
use Modules\CustomFields\Application\Print\PrintTemplateService;
use Modules\CustomFields\Application\Print\TemplatedDocumentRenderer;
use Modules\CustomFields\Application\Print\TemplatePortability;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Controllers\Concerns\InteractsWithCustomFields;
use Modules\CustomFields\Http\Requests\AssignDocumentTemplateRequest;
use Modules\CustomFields\Http\Requests\ImportPrintTemplateRequest;
use Modules\CustomFields\Http\Requests\PreviewPrintTemplateRequest;
use Modules\CustomFields\Http\Requests\SavePrintTemplateRequest;
use Modules\CustomFields\Http\Resources\PrintTemplateResource;
use Modules\CustomFields\Models\PrintTemplate;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response as SymfonyResponse;

/**
 * Print / PDF templates: list, create, edit, duplicate, default, JSON export and import, live preview (PDF or HTML, with sample or real data) and the PDF
 * of a document with a chosen template. System templates are read only.
 */
final class PrintTemplateController extends Controller
{
    use ApiResponse;
    use InteractsWithCustomFields;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/custom-fields/print-templates', operationId: 'printTemplatesIndex', summary: 'Print templates of the company and the system templates', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Templates')])]
    public function index(Request $request): JsonResponse
    {
        Gate::authorize('viewAny', PrintTemplate::class);

        $query = PrintTemplate::query()->orderBy('document_type')->orderByDesc('is_default')->orderBy('name');

        foreach (['document_type', 'language', 'brand', 'product_line'] as $filter) {
            if ($request->filled($filter)) {
                $query->where($filter, (string) $request->query($filter));
            }
        }

        return $this->successResponse(PrintTemplateResource::collection($query->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/print-templates', operationId: 'printTemplatesStore', summary: 'Create a print template', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function store(SavePrintTemplateRequest $request, PrintTemplateService $service): JsonResponse
    {
        Gate::authorize('create', PrintTemplate::class);

        return $this->successResponse(new PrintTemplateResource($service->create($request->validated())), $this->message('template_saved'), 201);
    }

    #[OA\Get(path: '/api/v1/custom-fields/print-templates/{id}', operationId: 'printTemplatesShow', summary: 'A print template with its blocks', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Template')])]
    public function show(string $id): JsonResponse
    {
        $template = PrintTemplate::query()->findOrFail($id);
        Gate::authorize('view', $template);

        return $this->successResponse(new PrintTemplateResource($template), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/custom-fields/print-templates/{id}', operationId: 'printTemplatesUpdate', summary: 'Update a print template', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function update(SavePrintTemplateRequest $request, string $id, PrintTemplateService $service): JsonResponse
    {
        $template = PrintTemplate::query()->findOrFail($id);
        Gate::authorize('update', $template);

        return $this->successResponse(new PrintTemplateResource($service->update($template, $request->validated())), $this->message('template_saved'));
    }

    #[OA\Delete(path: '/api/v1/custom-fields/print-templates/{id}', operationId: 'printTemplatesDestroy', summary: 'Delete a print template of the company', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PrintTemplateService $service): JsonResponse
    {
        $template = PrintTemplate::query()->findOrFail($id);
        Gate::authorize('delete', $template);
        $service->delete($template);

        return $this->successResponse(null, $this->message('template_deleted'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/print-templates/{id}/duplicate', operationId: 'printTemplatesDuplicate', summary: 'Copy a template (also a system template) into the company', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 201, description: 'Copied')])]
    public function duplicate(string $id, PrintTemplateService $service): JsonResponse
    {
        $template = PrintTemplate::query()->findOrFail($id);
        Gate::authorize('view', $template);
        Gate::authorize('create', PrintTemplate::class);

        return $this->successResponse(new PrintTemplateResource($service->duplicate($template)), $this->message('template_saved'), 201);
    }

    #[OA\Post(path: '/api/v1/custom-fields/print-templates/{id}/default', operationId: 'printTemplatesDefault', summary: 'Make a template the default of its document type and scope', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Default set')])]
    public function setDefault(string $id, PrintTemplateService $service): JsonResponse
    {
        $template = PrintTemplate::query()->findOrFail($id);
        Gate::authorize('view', $template);
        Gate::authorize('create', PrintTemplate::class);

        return $this->successResponse(new PrintTemplateResource($service->setDefault($template)), $this->message('template_default'));
    }

    #[OA\Get(path: '/api/v1/custom-fields/print-templates/{id}/export', operationId: 'printTemplatesExport', summary: 'Versioned JSON export of a template (layout, styles, blocks, custom field bindings)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Envelope')])]
    public function export(Request $request, string $id, TemplatePortability $portability): JsonResponse
    {
        $template = PrintTemplate::query()->findOrFail($id);
        Gate::authorize('view', $template);
        $envelope = $portability->export($template);

        if ($request->boolean('download')) {
            return response()->json($envelope, 200, ['Content-Disposition' => 'attachment; filename="print-template-'.$template->code.'.json"'], JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES);
        }

        return $this->successResponse($envelope, $this->message('template_exported'));
    }

    #[OA\Post(path: '/api/v1/custom-fields/print-templates/import', operationId: 'printTemplatesImport', summary: 'Import a template exported from another company (skip, rename or replace on a code conflict)', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 201, description: 'Imported')])]
    public function import(ImportPrintTemplateRequest $request, TemplatePortability $portability): JsonResponse
    {
        Gate::authorize('create', PrintTemplate::class);
        $result = $portability->import((array) $request->validated('envelope'), (string) ($request->validated('strategy') ?? 'rename'));

        return $this->successResponse([
            'status' => $result['status'],
            'template' => new PrintTemplateResource($result['template']),
            'warnings' => $result['warnings'],
        ], $this->message('template_imported'), $result['status'] === 'created' ? 201 : 200);
    }

    #[OA\Post(path: '/api/v1/custom-fields/print-templates/preview', operationId: 'printTemplatesPreview', summary: 'Render a template (saved or unsaved) with sample data or a real document, as PDF or HTML', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'PDF or HTML')])]
    public function preview(PreviewPrintTemplateRequest $request, TemplatedDocumentRenderer $renderer, DocumentDataBuilder $builder, DocumentPdfService $documents): SymfonyResponse
    {
        Gate::authorize('viewAny', PrintTemplate::class);

        $type = (string) $request->validated('document_type');
        $language = (string) ($request->validated('locale') ?? strtolower(substr(app()->getLocale(), 0, 2)));
        $template = $request->validated('template_id') !== null
            ? PrintTemplate::query()->findOrFail($request->validated('template_id'))
            : (array) $request->validated('template');
        $entity = CustomFieldEntity::from($type);

        if ($request->validated('document_id') !== null) {
            $class = $entity->modelClass();
            $document = $class::query()->findOrFail($request->validated('document_id'));
            $data = $builder->fromDocument($document, $entity, $documents->normalisedData($document, ['locale' => $language]), $language);
        } else {
            $data = $builder->sample($type, $language);
        }

        if ($request->validated('format') === 'html') {
            return new Response($renderer->html($template, $data, 'dompdf'), 200, ['Content-Type' => 'text/html; charset=UTF-8']);
        }

        return new Response($renderer->pdf($template, $data), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="preview.pdf"']);
    }

    #[OA\Get(path: '/api/v1/custom-fields/documents/{entity}/{id}/pdf', operationId: 'printTemplatesDocumentPdf', summary: 'PDF of an invoice, quote or delivery note, optionally with a chosen template', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function documentPdf(Request $request, string $entity, string $id, DocumentPdfService $documents): SymfonyResponse
    {
        $target = $this->documentEntity($entity);
        $class = $target->modelClass();
        $document = $class::query()->findOrFail($id);
        $this->allow('view', $document);

        if ($request->filled('template_id')) {
            $template = PrintTemplate::query()->where('document_type', $target->value)->where('is_active', true)->findOrFail((string) $request->query('template_id'));
            $document->setAttribute('print_template_id', $template->id);
        }

        $pdf = $documents->render($document, array_filter(['locale' => $request->query('locale')]));

        return new Response($pdf->content, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$pdf->filename.'"']);
    }

    #[OA\Put(path: '/api/v1/custom-fields/documents/{entity}/{id}/template', operationId: 'printTemplatesAssign', summary: 'Choose (or clear) the print template of one document', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Assigned')])]
    public function assign(AssignDocumentTemplateRequest $request, string $entity, string $id): JsonResponse
    {
        $target = $this->documentEntity($entity);
        $class = $target->modelClass();
        $this->allow('update', $class::query()->findOrFail($id));
        $templateId = $request->validated('print_template_id');

        if ($templateId !== null) {
            PrintTemplate::query()->where('document_type', $target->value)->where('is_active', true)->findOrFail($templateId);
        }

        // Plain update: choosing how a document prints is not a change of the document itself (issued invoices stay locked).
        $class::query()->whereKey($id)->update(['print_template_id' => $templateId]);

        return $this->successResponse(['print_template_id' => $templateId], $this->message('template_assigned'));
    }

    /**
     * The policy of the document decides when it has one; the module access rule of the route covers the rest.
     */
    private function allow(string $ability, mixed $subject): void
    {
        if (Gate::getPolicyFor($subject) !== null) {
            Gate::authorize($ability, $subject);
        }
    }

    private function documentEntity(string $entity): CustomFieldEntity
    {
        $target = $this->entity($entity);
        abort_unless(in_array($target->value, PrintTemplate::DOCUMENT_TYPES, true), 404);

        return $target;
    }
}
