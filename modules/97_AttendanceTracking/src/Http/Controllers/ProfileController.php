<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Services\AttendanceProfileService;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\AttendanceProfileRequest;
use Modules\AttendanceTracking\Http\Resources\ProfileResource;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use OpenApi\Attributes as OA;

/**
 * The labour regime profile of each employee (jurisdiction, SECO regime, contractual week, cross-border and meal voucher rules).
 */
final class ProfileController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/profiles', operationId: 'attendanceProfilesIndex', summary: 'Stored attendance profiles (filter by jurisdiction, seco_regime)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Profiles')])]
    public function index(AttendanceProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', EmployeeAttendanceProfile::class);

        return $this->paged($service->paginate(request()->query(), $this->perPage()), ProfileResource::class);
    }

    #[OA\Get(path: '/api/v1/attendance/profiles/{employeeId}', operationId: 'attendanceProfilesShow', summary: 'The profile of an employee, or the default of the establishment when none was saved', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function show(string $employeeId, AttendanceProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', EmployeeAttendanceProfile::class);

        return $this->successResponse(new ProfileResource($service->show($employeeId)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/attendance/profiles/{employeeId}', operationId: 'attendanceProfilesSave', summary: 'Create or change the profile of an employee (the waiver of art. 73a needs more than CHF 120,000 and a signed waiver)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function save(string $employeeId, AttendanceProfileRequest $request, AttendanceProfileService $service): JsonResponse
    {
        Gate::authorize('manage', EmployeeAttendanceProfile::class);

        return $this->successResponse(new ProfileResource($service->save($employeeId, $request->validated())), $this->message('profile_saved'));
    }
}
