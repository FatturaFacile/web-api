<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\DockScheduling\Application\Services\DockSchedulingDictionary;
use Modules\DockScheduling\Application\Services\KioskService;
use Modules\DockScheduling\Application\Services\PublicBookingService;
use Modules\DockScheduling\Application\Services\PublicTenantResolver;
use Modules\DockScheduling\Http\Requests\ConfirmBookingRequest;
use Modules\DockScheduling\Http\Requests\KioskCheckInRequest;
use Modules\DockScheduling\Http\Requests\KioskLookupRequest;
use Modules\DockScheduling\Http\Requests\PublicBookingPageRequest;
use Modules\DockScheduling\Http\Requests\PublicDictionaryRequest;
use Modules\DockScheduling\Models\DockAppointment;
use OpenApi\Attributes as OA;

/**
 * Account-less pages: the carrier self-booking portal (the unguessable token of the link is the credential) and the multilingual gate kiosk (signed QR code,
 * or booking reference + plate). The credential selects the tenant, the endpoints are throttled by IP.
 */
final class PublicDockController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly PublicTenantResolver $resolver,
        private readonly PublicBookingService $bookings,
        private readonly KioskService $kiosk,
        private readonly DockSchedulingDictionary $dictionary,
    ) {}

    #[OA\Get(path: '/api/v1/public/dock-scheduling/dictionary', operationId: 'dockSchedulingPublicDictionary', summary: 'Texts of the carrier portal or of the gate kiosk in it / de / fr / en / pl / ro', tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'locale', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['it', 'de', 'fr', 'en', 'pl', 'ro'])), new OA\Parameter(name: 'scope', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['portal', 'kiosk']))], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(PublicDictionaryRequest $request): JsonResponse
    {
        $data = $request->validated();
        $locale = $this->dictionary->language($data['locale'] ?? null);
        $scope = $data['scope'] ?? 'portal';

        return $this->successResponse([
            'locale' => $locale,
            'scope' => $scope,
            'version' => (string) config('dock_scheduling.safety_rules_version'),
            'texts' => $this->dictionary->scope($locale, $scope),
        ]);
    }

    #[OA\Get(path: '/api/v1/public/dock-booking/{token}', operationId: 'dockSchedulingPublicBookingShow', summary: 'Appointment, warehouse and free slots of the booking link', tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Booking page'), new OA\Response(response: 404, description: 'link_invalid'), new OA\Response(response: 410, description: 'link_expired')])]
    public function show(PublicBookingPageRequest $request, string $token): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($this->resolver->withToken($token, fn (DockAppointment $appointment): array => $this->bookings->page($appointment, $data['date'] ?? null)));
    }

    #[OA\Post(path: '/api/v1/public/dock-booking/{token}/confirm', operationId: 'dockSchedulingPublicBookingConfirm', summary: 'Confirm the slot with the plates and the driver data and get the yard access pass', tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Yard access pass'), new OA\Response(response: 409, description: 'slot_unavailable')])]
    public function confirm(ConfirmBookingRequest $request, string $token): JsonResponse
    {
        $data = $request->validated();
        $pass = $this->resolver->withToken($token, fn (DockAppointment $appointment): array => $this->bookings->confirm($appointment, $data));

        return $this->successResponse($pass, $this->dictionary->message($data['locale'] ?? $data['driver_language'], 'BOOKING_CONFIRMED'));
    }

    #[OA\Get(path: '/api/v1/public/dock-booking/{token}/pass', operationId: 'dockSchedulingPublicBookingPass', summary: 'Yard access pass with the QR code', tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Yard access pass')])]
    public function pass(string $token): JsonResponse
    {
        return $this->successResponse($this->resolver->withToken($token, fn (DockAppointment $appointment): array => $this->bookings->pass($appointment)));
    }

    #[OA\Post(path: '/api/v1/public/dock-kiosk/lookup', operationId: 'dockSchedulingPublicKioskLookup', summary: 'Find a booking from the scanned QR code or from reference + plate', tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Booking summary'), new OA\Response(response: 404, description: 'booking_not_found')])]
    public function lookup(KioskLookupRequest $request): JsonResponse
    {
        return $this->successResponse($this->kiosk->lookup($request->validated()));
    }

    #[OA\Post(path: '/api/v1/public/dock-kiosk/check-in', operationId: 'dockSchedulingPublicKioskCheckIn', summary: 'Gate check-in with the signed safety rules and the PPE check', tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Waiting bay'), new OA\Response(response: 422, description: 'ppe_incomplete or signature_required')])]
    public function checkIn(KioskCheckInRequest $request): JsonResponse
    {
        $result = $this->kiosk->checkIn($request->validated(), $request->ip());

        return $this->successResponse($result, (string) $result['message']);
    }
}
