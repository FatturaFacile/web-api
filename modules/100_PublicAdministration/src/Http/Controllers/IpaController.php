<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Resources\ContactResource;
use App\Http\Responses\ApiResponse;
use App\Models\Contact;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PublicAdministration\Application\Queries\NsoOrderQueries;
use Modules\PublicAdministration\Application\Services\IpaRegistry;
use Modules\PublicAdministration\Application\Services\IpaRegistryImporter;
use Modules\PublicAdministration\Http\Controllers\Concerns\InteractsWithPublicAdministration;
use Modules\PublicAdministration\Http\Requests\ImportIpaRegistryRequest;
use Modules\PublicAdministration\Http\Requests\LookupIpaRequest;
use Modules\PublicAdministration\Http\Requests\SearchIpaRequest;
use Modules\PublicAdministration\Http\Resources\IpaOfficeResource;
use Modules\PublicAdministration\Models\IpaOffice;
use OpenApi\Attributes as OA;

/**
 * IPA registry (indicepa.gov.it): lookup and verification of a Codice Univoco Ufficio, autocomplete of the offices, verification of a customer and import of
 * the open data file of the registry into the local cache.
 */
final class IpaController extends Controller
{
    use ApiResponse;
    use InteractsWithPublicAdministration;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/public-administration/ipa/lookup', operationId: 'publicAdministrationIpaLookup', summary: 'Verify a Codice Univoco Ufficio against the IPA registry', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'code', in: 'query', required: true, schema: new OA\Schema(type: 'string', minLength: 6, maxLength: 6)), new OA\Parameter(name: 'refresh', in: 'query', required: false, schema: new OA\Schema(type: 'boolean'))], responses: [new OA\Response(response: 200, description: 'Status of the code (verified, not_found, inactive, unavailable) and the office'), new OA\Response(response: 422, description: 'Code not formally valid')])]
    public function lookup(LookupIpaRequest $request, IpaRegistry $registry): JsonResponse
    {
        Gate::authorize('viewAny', IpaOffice::class);

        $result = $registry->lookup((string) $request->validated('code'), (bool) $request->validated('refresh', false));

        return $this->successResponse([
            'code' => (string) $request->validated('code'),
            'status' => $result->status->value,
            'source' => $result->source,
            'reason' => $result->reason,
            'office' => $result->office !== null ? new IpaOfficeResource($result->office) : null,
        ], $this->message('ipa_checked'));
    }

    #[OA\Get(path: '/api/v1/public-administration/ipa/search', operationId: 'publicAdministrationIpaSearch', summary: 'Search offices of the IPA registry by code or name (autocomplete)', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'q', in: 'query', required: true, schema: new OA\Schema(type: 'string', minLength: 2))], responses: [new OA\Response(response: 200, description: 'Offices')])]
    public function search(SearchIpaRequest $request, NsoOrderQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', IpaOffice::class);

        return $this->successResponse(IpaOfficeResource::collection($queries->searchOffices((string) $request->validated('q'), (int) $request->validated('limit', 10))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/public-administration/contacts/{contact}/verify-ipa', operationId: 'publicAdministrationVerifyContactIpa', summary: 'Verify the Codice Univoco Ufficio of a customer and keep the outcome on it', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'contact', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The customer with the IPA snapshot'), new OA\Response(response: 404, description: 'Customer not found')])]
    public function verifyContact(string $contact, IpaRegistry $registry): JsonResponse
    {
        $model = Contact::query()->findOrFail($contact);
        Gate::authorize('update', $model);

        $result = $registry->verifyContact($model);

        return $this->successResponse([
            'status' => $result->status->value,
            'source' => $result->source,
            'contact' => new ContactResource($model->refresh()),
            'office' => $result->office !== null ? new IpaOfficeResource($result->office) : null,
        ], $this->message('ipa_checked'));
    }

    #[OA\Post(path: '/api/v1/public-administration/ipa/import', operationId: 'publicAdministrationIpaImport', summary: 'Import the open data file of the IPA registry into the local cache of the company', security: self::SECURITY, tags: ['Public administration'], requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(required: ['file'], properties: [new OA\Property(property: 'file', type: 'string', format: 'binary')]))), responses: [new OA\Response(response: 200, description: 'Offices read and imported'), new OA\Response(response: 422, description: 'Invalid file')])]
    public function import(ImportIpaRegistryRequest $request, IpaRegistryImporter $importer): JsonResponse
    {
        Gate::authorize('create', IpaOffice::class);

        $file = $request->file('file');
        $counts = $importer->importFile((string) $file?->getRealPath());

        return $this->successResponse($counts, $this->message('ipa_imported'));
    }
}
