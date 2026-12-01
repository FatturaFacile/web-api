<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Illuminate\Http\Response;
use Modules\AttendanceTracking\Application\Handlers\ExportInspectionAuditReportHandler;
use Modules\AttendanceTracking\Application\Queries\ExportInspectionAuditReportQuery;
use Modules\AttendanceTracking\Application\Services\AuditReportRenderer;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Http\Requests\AuditExportRequest;
use OpenApi\Attributes as OA;

/**
 * The inspection-ready audit: the SECO / ArG audit (Switzerland) and the LUL / D.Lgs. 66/2003 audit (Italy) as a file download.
 */
final class AuditExportController extends Controller
{
    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/audit-export', operationId: 'attendanceAuditExport', summary: 'Inspection audit as CSV, JSON or PDF (jurisdiction, from, to, employee_id, department_id, format)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'The file')])]
    public function export(AuditExportRequest $request, ExportInspectionAuditReportHandler $handler, AuditReportRenderer $renderer): Response
    {
        $report = $handler->handle(new ExportInspectionAuditReportQuery(
            Jurisdiction::from((string) $request->validated('jurisdiction')),
            CarbonImmutable::parse((string) $request->validated('from'), 'UTC')->startOfDay(),
            CarbonImmutable::parse((string) $request->validated('to'), 'UTC')->startOfDay(),
            $request->filled('employee_id') ? (string) $request->validated('employee_id') : null,
            $request->filled('department_id') ? (string) $request->validated('department_id') : null,
        ));

        $file = $renderer->render($report, (string) $request->validated('format', 'csv'));

        return new Response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'Cache-Control' => 'no-store',
        ]);
    }
}
