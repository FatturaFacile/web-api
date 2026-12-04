<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SiemAccessLogs\Application\Commands\ExportSysAdminAccessLogPackageCommand;
use Modules\SiemAccessLogs\Application\Commands\ExportSysAdminAccessLogPackageHandler;
use Modules\SiemAccessLogs\Http\Controllers\Concerns\InteractsWithSiem;
use Modules\SiemAccessLogs\Http\Requests\ComplianceExportRequest;
use OpenApi\Attributes as OA;

/**
 * Signed inspection packages for the Garante Privacy (IT) and the IFPDT / nLPD (CH).
 */
final class ComplianceExportController extends Controller
{
    use ApiResponse;
    use InteractsWithSiem;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/security/compliance-exports', operationId: 'siemComplianceExport', summary: 'Generates the signed inspection package of the administrator access log (IT Garante / CH nLPD)', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 201, description: 'Package')])]
    public function store(ComplianceExportRequest $request, ExportSysAdminAccessLogPackageHandler $handler): JsonResponse
    {
        $package = $handler->handle(new ExportSysAdminAccessLogPackageCommand(
            tenantId: $this->tenantId(),
            jurisdiction: (string) $request->validated('jurisdiction'),
            actorUserId: (string) $this->actor($request)->getKey(),
            from: $this->date($request->validated('from')),
            to: $this->date($request->validated('to'), true),
            administratorAccessOnly: (bool) $request->validated('administrator_access_only', true),
        ));

        return $this->createdResponse($package, $this->message('export_generated'));
    }
}
