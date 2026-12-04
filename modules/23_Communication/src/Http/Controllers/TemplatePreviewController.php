<?php

declare(strict_types=1);

namespace Modules\Communication\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Communication\Http\Requests\PreviewTemplateRequest;
use Modules\Communication\Services\DocumentPlaceholderResolver;
use Modules\Communication\Services\TemplateRenderingService;
use OpenApi\Attributes as OA;

/**
 * Dynamic placeholders, live preview and letter PDF of the message templates.
 */
final class TemplatePreviewController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly TemplateRenderingService $rendering, private readonly DocumentPlaceholderResolver $placeholders) {}

    #[OA\Get(path: '/api/v1/communication/templates/placeholders', operationId: 'listTemplatePlaceholders', summary: 'Placeholders a template can use', description: 'The dynamic placeholders ({{ client_name }}, {{ invoice_number }}...) with their group, description and a sample value.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Communication Templates'], responses: [
        new OA\Response(response: 200, description: 'The placeholders', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function placeholders(): JsonResponse
    {
        return $this->successResponse(array_map(
            fn (array $entry): array => [...$entry, 'description' => __("communication_placeholders.{$entry['name']}")],
            $this->placeholders->catalogue(),
        ), 'Placeholders listed');
    }

    #[OA\Post(path: '/api/v1/communication/templates/live-preview', operationId: 'livePreviewCommunicationTemplate', summary: 'Live preview of a template', description: 'Renders a saved template or a text being typed. Values come from the invoice or quote chosen, or from sample data; a placeholder without a value stays as written and is reported in `unresolved`.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Communication Templates'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'template_id', type: 'string', format: 'uuid', nullable: true),
        new OA\Property(property: 'subject', type: 'string', nullable: true),
        new OA\Property(property: 'body', type: 'string', nullable: true),
        new OA\Property(property: 'document_type', type: 'string', enum: ['invoice', 'quote'], nullable: true),
        new OA\Property(property: 'document_id', type: 'string', format: 'uuid', nullable: true),
        new OA\Property(property: 'variables', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'string')),
    ])), responses: [
        new OA\Response(response: 200, description: 'The rendered subject and body', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 404, description: 'Template or document not found in the active company', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'Invalid input', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
    ])]
    public function livePreview(PreviewTemplateRequest $request): JsonResponse
    {
        return $this->successResponse($this->rendering->preview($request->validated()), 'Template rendered');
    }

    #[OA\Post(path: '/api/v1/communication/templates/letter-pdf', operationId: 'renderCommunicationTemplateLetterPdf', summary: 'Render a template as a letter PDF', description: 'The filled-in template on the letterhead of the company. Same input as the live preview.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Communication Templates'], responses: [
        new OA\Response(response: 200, description: 'The letter', content: new OA\MediaType(mediaType: 'application/pdf')),
        new OA\Response(response: 404, description: 'Template or document not found in the active company', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'Invalid input', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
    ])]
    public function letterPdf(PreviewTemplateRequest $request): Response
    {
        $pdf = $this->rendering->letter($request->validated());

        return new Response($pdf->content, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="'.$pdf->filename.'"']);
    }
}
