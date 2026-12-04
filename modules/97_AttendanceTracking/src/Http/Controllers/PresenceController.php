<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AttendanceTracking\Application\Handlers\GetTeamPresenceHandler;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\PresenceQueryRequest;
use OpenApi\Attributes as OA;

/**
 * The live presence board of the personnel office: who is working, on a break or out.
 */
final class PresenceController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/presence', operationId: 'attendancePresence', summary: 'Live team presence: employees working, on a break or out, with the totals per state', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Team presence')])]
    public function index(PresenceQueryRequest $request, GetTeamPresenceHandler $handler): JsonResponse
    {
        $presence = $handler->handle(
            $request->filled('state') ? (string) $request->validated('state') : null,
            $request->filled('department_id') ? (string) $request->validated('department_id') : null,
        );

        return $this->successResponse($presence, $this->message('loaded'));
    }
}
