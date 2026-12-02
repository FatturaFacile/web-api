<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Services\AttendanceSettingService;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\AttendanceSettingRequest;
use Modules\AttendanceTracking\Http\Resources\AttendanceSettingResource;
use Modules\AttendanceTracking\Models\AttendanceSetting;
use OpenApi\Attributes as OA;

/**
 * Company-level attendance configuration: default legal regime (CH / IT), standard working hours,
 * Italian annual overtime cap, geofence enforcement mode, GPS privacy disclosure key, and 5-year retention lock.
 */
final class AttendanceSettingController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/settings', operationId: 'attendanceSettingsShow', summary: 'Company attendance settings and privacy / retention defaults', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function show(AttendanceSettingService $service): JsonResponse
    {
        Gate::authorize('viewAny', AttendanceSetting::class);

        return $this->successResponse(new AttendanceSettingResource($service->get()), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/attendance/settings', operationId: 'attendanceSettingsUpdate', summary: 'Update company attendance settings (retention_lock_years minimum 5)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Settings saved')])]
    public function update(AttendanceSettingRequest $request, AttendanceSettingService $service): JsonResponse
    {
        Gate::authorize('manage', AttendanceSetting::class);

        return $this->successResponse(new AttendanceSettingResource($service->save($request->validated())), $this->message('settings_saved'));
    }
}
