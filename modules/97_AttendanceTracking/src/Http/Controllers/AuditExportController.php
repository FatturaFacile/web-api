<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Illuminate\Http\Response;
use Modules\AttendanceTracking\Application\Handlers\ExportInspectionAuditReportHandler;
use Modules\AttendanceTracking\Application\Handlers\ExportLulReportHandler;
use Modules\AttendanceTracking\Application\Handlers\ExportSecoReportHandler;
use Modules\AttendanceTracking\Application\Queries\ExportInspectionAuditReportQuery;
use Modules\AttendanceTracking\Application\Queries\ExportLulReportQuery;
use Modules\AttendanceTracking\Application\Queries\ExportSecoReportQuery;
use Modules\AttendanceTracking\Application\Services\AuditReportRenderer;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Http\Requests\AuditExportRequest;
use Modules\AttendanceTracking\Http\Requests\LulExportRequest;
use Modules\AttendanceTracking\Http\Requests\SecoExportRequest;
use OpenApi\Attributes as OA;

/**
 * The inspection-ready audit: the SECO / ArG audit (Switzerland) and the LUL / D.Lgs. 66/2003 audit (Italy) as a file download.
 */
final class AuditExportController extends Controller
{
    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/audit-export', operationId: 'attendanceAuditExport', summary: 'Inspection audit as CSV, XLSX, JSON or PDF (jurisdiction, from, to, employee_id, department_id, format)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'The file')])]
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

    #[OA\Get(path: '/api/v1/attendance/exports/lul', operationId: 'attendanceExportLul', summary: 'Italy LUL monthly attendance matrix export (month=YYYY-MM, format=csv|xlsx|pdf|json)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'LUL export file')])]
    public function exportLul(LulExportRequest $request, ExportLulReportHandler $handler, AuditReportRenderer $renderer): Response
    {
        [$year, $month] = array_map('intval', explode('-', (string) $request->validated('month')));

        $report = $handler->handle(new ExportLulReportQuery(
            year: $year,
            month: $month,
            employeeId: $request->filled('employee_id') ? (string) $request->validated('employee_id') : null,
            departmentId: $request->filled('department_id') ? (string) $request->validated('department_id') : null,
        ));

        $file = $renderer->renderLul($report, (string) $request->validated('format', 'csv'));

        return new Response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'Cache-Control' => 'no-store',
        ]);
    }

    #[OA\Get(path: '/api/v1/attendance/exports/seco', operationId: 'attendanceExportSeco', summary: 'Switzerland SECO / OLL 1 full inspection audit export (from, to, format=csv|xlsx|pdf|json) including rectification log', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'SECO export file')])]
    public function exportSeco(SecoExportRequest $request, ExportSecoReportHandler $handler, AuditReportRenderer $renderer): Response
    {
        $report = $handler->handle(new ExportSecoReportQuery(
            from: CarbonImmutable::parse((string) $request->validated('from'), 'UTC')->startOfDay(),
            to: CarbonImmutable::parse((string) $request->validated('to'), 'UTC')->startOfDay(),
            employeeId: $request->filled('employee_id') ? (string) $request->validated('employee_id') : null,
            departmentId: $request->filled('department_id') ? (string) $request->validated('department_id') : null,
        ));

        $file = $renderer->renderSeco($report, (string) $request->validated('format', 'csv'));

        return new Response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'Cache-Control' => 'no-store',
        ]);
    }
}
