<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\InternationalTaxEngine\Application\Commands\CompileQuarterlyOssIossDeclarationCommand;
use Modules\InternationalTaxEngine\Application\Commands\CompileQuarterlyOssIossDeclarationHandler;
use Modules\InternationalTaxEngine\Application\Commands\ExportOssReturnXmlCommand;
use Modules\InternationalTaxEngine\Application\Commands\ExportOssReturnXmlHandler;
use Modules\InternationalTaxEngine\Application\Commands\MarkOssReturnSubmittedCommand;
use Modules\InternationalTaxEngine\Application\Commands\MarkOssReturnSubmittedHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetOssReturnsHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetOssReturnsQuery;
use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Http\Controllers\Concerns\InteractsWithTaxEngine;
use Modules\InternationalTaxEngine\Http\Requests\CompileOssReturnRequest;
use Modules\InternationalTaxEngine\Http\Resources\OssReturnResource;
use Modules\InternationalTaxEngine\Models\OssReturn;
use Modules\InternationalTaxEngine\Models\OssXmlFile;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Quarterly EU OSS / IOSS returns: compile from the ledger, review, export the XML for the Agenzia delle Entrate portal, mark as filed.
 */
final class OssReturnController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxEngine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-engine/oss-returns', operationId: 'taxEngineOssReturns', summary: 'OSS / IOSS returns of the company', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Returns')])]
    public function index(GetOssReturnsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', OssReturn::class);

        $year = request()->query('year');
        $regime = request()->query('regime_type');
        $returns = $handler->handle(new GetOssReturnsQuery(
            regimeType: is_string($regime) && OssRegimeType::tryFrom($regime) !== null ? $regime : null,
            year: is_numeric($year) ? (int) $year : null,
        ));

        return $this->successResponse(OssReturnResource::collection($returns), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/tax-engine/oss-returns/{id}', operationId: 'taxEngineOssReturnShow', summary: 'One OSS / IOSS return with its lines by Member State of consumption', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Return')])]
    public function show(string $id, GetOssReturnsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', OssReturn::class);

        $return = $handler->handle(new GetOssReturnsQuery(returnId: $id))->first() ?? throw TaxEngineException::because('return_not_found', [], 404);

        return $this->successResponse(new OssReturnResource($return), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/tax-engine/oss-returns/compile', operationId: 'taxEngineOssReturnCompile', summary: 'Compile the OSS / IOSS return of a quarter from the cross-border ledger', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 201, description: 'Return compiled')])]
    public function compile(CompileOssReturnRequest $request, CompileQuarterlyOssIossDeclarationHandler $handler): JsonResponse
    {
        Gate::authorize('create', OssReturn::class);

        $return = $handler->handle(new CompileQuarterlyOssIossDeclarationCommand(
            OssRegimeType::from((string) $request->input('regime_type')),
            (string) $request->input('quarter_period'),
            $this->userId(),
        ));

        return $this->successResponse(new OssReturnResource($return), $this->message('return_compiled'), 201);
    }

    #[OA\Post(path: '/api/v1/tax-engine/oss-returns/{id}/export-xml', operationId: 'taxEngineOssReturnExportXml', summary: 'Export the return as schema-validated XML', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'XML exported')])]
    public function exportXml(string $id, ExportOssReturnXmlHandler $handler): JsonResponse
    {
        Gate::authorize('update', OssReturn::class);

        $file = $handler->handle(new ExportOssReturnXmlCommand($id, $this->userId()));

        return $this->successResponse([
            'file_id' => (string) $file->id,
            'file_name' => $file->file_name,
            'schema_version' => $file->schema_version,
            'sha256_checksum' => $file->sha256_checksum,
            'xsd_valid' => $file->xsd_valid,
            'download_url' => url('/api/v1/tax-engine/oss-returns/'.$id.'/xml'),
        ], $this->message('xml_exported'));
    }

    #[OA\Get(path: '/api/v1/tax-engine/oss-returns/{id}/xml', operationId: 'taxEngineOssReturnDownloadXml', summary: 'Download the exported XML of a return', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'XML file')])]
    public function downloadXml(string $id): StreamedResponse
    {
        Gate::authorize('viewAny', OssReturn::class);

        $return = OssReturn::query()->find($id) ?? throw TaxEngineException::because('return_not_found', [], 404);
        $file = $return->exported_xml_file_id === null ? null : OssXmlFile::query()->find($return->exported_xml_file_id);

        if ($file === null) {
            throw TaxEngineException::because('xml_not_exported', ['quarter' => $return->quarter_period], 404);
        }

        return response()->streamDownload(static function () use ($file): void {
            echo $file->xml_payload;
        }, $file->file_name, ['Content-Type' => 'application/xml; charset=UTF-8', 'X-Checksum-Sha256' => $file->sha256_checksum]);
    }

    #[OA\Post(path: '/api/v1/tax-engine/oss-returns/{id}/submit', operationId: 'taxEngineOssReturnSubmit', summary: 'Record that the exported return was filed on the portal', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Return marked as submitted')])]
    public function submit(string $id, MarkOssReturnSubmittedHandler $handler): JsonResponse
    {
        Gate::authorize('update', OssReturn::class);

        return $this->successResponse(new OssReturnResource($handler->handle(new MarkOssReturnSubmittedCommand($id))), $this->message('return_submitted'));
    }
}
