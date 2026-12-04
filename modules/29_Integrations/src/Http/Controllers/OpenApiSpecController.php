<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\BinaryFileResponse;

/**
 * Serves the generated OpenAPI 3.1 specification of the public API to the owners and admins of a tenant (the developer
 * portal reads it). It is the file l5-swagger generates, so it always matches the annotated controllers. The ETag lets
 * clients revalidate instead of downloading it again.
 */
final class OpenApiSpecController extends Controller
{
    use ApiResponse;

    #[OA\Get(path: '/api/v1/openapi.json', operationId: 'getOpenApiSpecification', summary: 'OpenAPI 3.1 specification', description: 'The complete OpenAPI document of the API. Supports If-None-Match.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Integrations'], responses: [
        new OA\Response(response: 200, description: 'The OpenAPI document'),
        new OA\Response(response: 304, description: 'Not modified'),
        new OA\Response(response: 404, description: 'The specification has not been generated', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function json(Request $request): BinaryFileResponse|JsonResponse|Response
    {
        return $this->serve($request, 'api-docs.json', 'application/json');
    }

    #[OA\Get(path: '/api/v1/openapi.yaml', operationId: 'getOpenApiSpecificationYaml', summary: 'OpenAPI 3.1 specification (YAML)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Integrations'], responses: [
        new OA\Response(response: 200, description: 'The OpenAPI document as YAML'),
        new OA\Response(response: 404, description: 'The specification has not been generated', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function yaml(Request $request): BinaryFileResponse|JsonResponse|Response
    {
        return $this->serve($request, 'api-docs.yaml', 'application/x-yaml');
    }

    private function serve(Request $request, string $file, string $contentType): BinaryFileResponse|JsonResponse|Response
    {
        $path = rtrim((string) config('api_keys.openapi_directory'), '/\\').DIRECTORY_SEPARATOR.$file;

        if (! is_file($path)) {
            return $this->problemDetailsResponse(title: 'Not Found', detail: 'The OpenAPI specification has not been generated yet.', status: Response::HTTP_NOT_FOUND);
        }

        $etag = '"'.md5_file($path).'"';

        if ($request->headers->get('If-None-Match') === $etag) {
            return response('', Response::HTTP_NOT_MODIFIED, ['ETag' => $etag]);
        }

        return response()->file($path, ['Content-Type' => $contentType, 'ETag' => $etag, 'Cache-Control' => 'private, max-age=300']);
    }
}
