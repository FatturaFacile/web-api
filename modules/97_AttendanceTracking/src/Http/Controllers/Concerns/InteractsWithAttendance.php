<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;

/**
 * User, paging, message and employee lookup of the request for the attendance controllers.
 */
trait InteractsWithAttendance
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }

    private function message(string $key): string
    {
        return __('attendance_tracking.messages.'.$key);
    }

    /**
     * The employee a request is about: the own employee, or - for the personnel office - the employee that was asked for. Anybody else asking for
     * another employee is refused.
     */
    private function employeeId(AttendanceDirectory $directory, ?string $requested): string
    {
        if ($requested !== null && Gate::allows('manage', EmployeeAttendanceProfile::class)) {
            return $requested;
        }

        $own = (string) $directory->employeeOfUser(request()->user())->id;

        if ($requested !== null && $requested !== $own) {
            Gate::authorize('manage', EmployeeAttendanceProfile::class);
        }

        return $own;
    }

    /**
     * @param  class-string<JsonResource>  $resource
     * @param  LengthAwarePaginator<int, *>  $page
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }
}
