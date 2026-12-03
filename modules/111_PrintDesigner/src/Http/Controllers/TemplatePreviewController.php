<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrintDesigner\Application\Handlers\RenderDocumentToPdfOrZplHandler;
use Modules\PrintDesigner\Application\Queries\PreviewPrintTemplateWithSampleOrRealDocumentQuery;
use Modules\PrintDesigner\Application\Services\DocumentLookupService;
use Modules\PrintDesigner\Application\Services\TemplateLifecycleService;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;
use Modules\PrintDesigner\Http\Controllers\Concerns\InteractsWithPrintDesigner;
use Modules\PrintDesigner\Http\Requests\PreviewTemplateRequest;
use Modules\PrintDesigner\Http\Requests\TemplateFilterRequest;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use OpenApi\Attributes as OA;

/**
 * Live preview of a template against a real tenant document or the localised sample data, and the lookup of the documents to pick.
 */
final class TemplatePreviewController extends Controller
{
    use ApiResponse;
    use InteractsWithPrintDesigner;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/print-templates/{id}/preview', operationId: 'printTemplatesPreview', summary: 'Render a template to PDF, ZPL or ESC/POS with a real document or sample data', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Rendered output')])]
    public function preview(PreviewTemplateRequest $request, string $id, TemplateLifecycleService $lifecycle, RenderDocumentToPdfOrZplHandler $renderer): JsonResponse
    {
        Gate::authorize('view', $lifecycle->find($id));

        $data = $request->validated();
        $output = (new PreviewPrintTemplateWithSampleOrRealDocumentQuery(
            $id,
            $data['document_id'] ?? null,
            $data['language'] ?? null,
            isset($data['format']) ? OutputFormat::from($data['format']) : null,
            $data['draft'] ?? null,
        ))->handle($renderer);

        return $this->successResponse([
            'format' => $output->format->value,
            'mime_type' => $output->format->mimeType(),
            'filename' => $output->filename,
            'language' => $output->language,
            'encoding' => $output->format->isBinary() ? 'base64' : 'text',
            'content' => $output->format->isBinary() ? base64_encode($output->content) : $output->content,
            'page_count' => $output->pageCount,
            'xml_embedded' => $output->xmlEmbedded,
            'formats' => $output->formats,
        ], $this->message('previewed'));
    }

    #[OA\Get(path: '/api/v1/print-templates/documents/lookup', operationId: 'printTemplatesDocumentLookup', summary: 'Search the real documents of the tenant to preview a template with', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Documents')])]
    public function lookup(TemplateFilterRequest $request, DocumentLookupService $lookup): JsonResponse
    {
        Gate::authorize('viewAny', PrintDocumentTemplate::class);

        $type = DocumentType::tryFrom((string) $request->validated('document_type'));

        return $this->successResponse($type === null ? [] : $lookup->lookup($type, $request->validated('search')), $this->message('listed'));
    }
}
