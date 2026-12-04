<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Services\GeofenceSiteService;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\GeofenceSiteRequest;
use Modules\AttendanceTracking\Http\Requests\IssueKioskTokenRequest;
use Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;
use OpenApi\Attributes as OA;

/**
 * Geofence sites and the secrets of their kiosk terminals.
 */
final class GeofenceSiteController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/geofence-sites', operationId: 'attendanceGeofenceSitesIndex', summary: 'Geofence sites (filter by is_active, country_code, q)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Sites')])]
    public function index(GeofenceSiteService $service): JsonResponse
    {
        Gate::authorize('viewAny', VirtualGeofenceSite::class);

        return $this->paged($service->paginate(request()->query(), $this->perPage()), GeofenceSiteResource::class);
    }

    #[OA\Post(path: '/api/v1/attendance/geofence-sites', operationId: 'attendanceGeofenceSitesStore', summary: 'Create a geofence site (position, radius, allowed Wi-Fi networks)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 201, description: 'Site')])]
    public function store(GeofenceSiteRequest $request, GeofenceSiteService $service): JsonResponse
    {
        Gate::authorize('create', VirtualGeofenceSite::class);

        return $this->createdResponse(new GeofenceSiteResource($service->create($request->validated(), $this->userId())), $this->message('site_saved'));
    }

    #[OA\Get(path: '/api/v1/attendance/geofence-sites/{id}', operationId: 'attendanceGeofenceSitesShow', summary: 'A geofence site', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Site')])]
    public function show(string $id, GeofenceSiteService $service): JsonResponse
    {
        $site = $service->find($id);
        Gate::authorize('view', $site);

        return $this->successResponse(new GeofenceSiteResource($site), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/attendance/geofence-sites/{id}', operationId: 'attendanceGeofenceSitesUpdate', summary: 'Change a geofence site', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Site')])]
    public function update(string $id, GeofenceSiteRequest $request, GeofenceSiteService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GeofenceSiteResource($service->update($id, $request->validated())), $this->message('site_saved'));
    }

    #[OA\Delete(path: '/api/v1/attendance/geofence-sites/{id}', operationId: 'attendanceGeofenceSitesDestroy', summary: 'Delete a geofence site (its past punches keep the reference)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, GeofenceSiteService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('site_deleted'));
    }

    #[OA\Post(path: '/api/v1/attendance/geofence-sites/{id}/kiosk-token', operationId: 'attendanceGeofenceSitesIssueKioskToken', summary: 'Issue the kiosk / hardware terminal token of a site: shown once, the previous token stops working', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Site and the one-time token')])]
    public function issueKioskToken(string $id, IssueKioskTokenRequest $request, GeofenceSiteService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $issued = $service->issueKioskToken($id);

        return $this->successResponse(['site' => new GeofenceSiteResource($issued['site']), 'kiosk_token' => $issued['token']], $this->message('kiosk_token_issued'));
    }

    #[OA\Delete(path: '/api/v1/attendance/geofence-sites/{id}/kiosk-token', operationId: 'attendanceGeofenceSitesRevokeKioskToken', summary: 'Revoke the kiosk / hardware terminal token of a site', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Site')])]
    public function revokeKioskToken(string $id, GeofenceSiteService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GeofenceSiteResource($service->revokeKioskToken($id)), $this->message('kiosk_token_revoked'));
    }
}
