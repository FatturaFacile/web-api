<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\CollaborationWorkspace\Application\Commands\SyncUserCalendarDeltaCommand;
use Modules\CollaborationWorkspace\Application\Handlers\SyncUserCalendarDeltaHandler;
use Modules\CollaborationWorkspace\Application\Queries\ListUserCalendarBindingsQuery;
use Modules\CollaborationWorkspace\Application\Services\CalendarBindingService;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Http\Requests\StoreCalendarBindingRequest;
use Modules\CollaborationWorkspace\Http\Requests\UpdateCalendarBindingRequest;
use Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;
use OpenApi\Attributes as OA;

/**
 * The Outlook 365 and Google calendars the signed in user binds to the ERP. A user only ever sees and changes their own bindings.
 */
final class CalendarBindingController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly CalendarBindingService $bindings,
        private readonly CollaborationDictionary $dictionary,
    ) {}

    #[OA\Get(path: '/api/v1/collaboration/calendar-bindings', operationId: 'collaborationCalendarBindingList', summary: 'Calendar bindings of the signed in user', security: self::SECURITY, tags: ['Collaboration'], responses: [new OA\Response(response: 200, description: 'List of bindings')])]
    public function index(ListUserCalendarBindingsQuery $query): JsonResponse
    {
        return $this->successResponse(CalendarBindingResource::collection($query->handle((string) request()->user()?->id))->resolve());
    }

    #[OA\Get(path: '/api/v1/collaboration/calendar-providers/{provider}/calendars', operationId: 'collaborationCalendarProviderCalendars', summary: 'Calendars of the linked account the user can bind', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'provider', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['microsoft_graph_outlook', 'google_calendar']))], responses: [new OA\Response(response: 200, description: 'List of id and name'), new OA\Response(response: 409, description: 'Account not linked')])]
    public function calendars(string $provider): JsonResponse
    {
        $type = CalendarProvider::tryFrom($provider) ?? abort(404);

        return $this->successResponse($this->bindings->calendars((string) request()->user()?->id, $type));
    }

    #[OA\Post(path: '/api/v1/collaboration/calendar-bindings', operationId: 'collaborationCalendarBindingCreate', summary: 'Bind a calendar of the linked account', security: self::SECURITY, tags: ['Collaboration'], responses: [new OA\Response(response: 201, description: 'Binding created'), new OA\Response(response: 409, description: 'Account not linked'), new OA\Response(response: 422, description: 'Unknown calendar')])]
    public function store(StoreCalendarBindingRequest $request): JsonResponse
    {
        $binding = $this->bindings->create((string) $this->tenants->getTenantId(), (string) $request->user()?->id, $request->validated());

        return $this->createdResponse(CalendarBindingResource::make($binding)->resolve(), $this->dictionary->message('COLLAB_WS.MSG.BINDING_CREATED'));
    }

    #[OA\Patch(path: '/api/v1/collaboration/calendar-bindings/{id}', operationId: 'collaborationCalendarBindingUpdate', summary: 'Change the direction or the record kinds of a binding', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Binding updated')])]
    public function update(UpdateCalendarBindingRequest $request, string $id): JsonResponse
    {
        $binding = $this->bindings->update($this->own($id), $request->validated());

        return $this->successResponse(CalendarBindingResource::make($binding)->resolve(), $this->dictionary->message('COLLAB_WS.MSG.BINDING_UPDATED'));
    }

    #[OA\Delete(path: '/api/v1/collaboration/calendar-bindings/{id}', operationId: 'collaborationCalendarBindingDelete', summary: 'Remove a binding (the events already in the calendar stay)', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Binding removed')])]
    public function destroy(string $id): JsonResponse
    {
        $this->bindings->delete($this->own($id));

        return $this->successResponse(null, $this->dictionary->message('COLLAB_WS.MSG.BINDING_DELETED'));
    }

    #[OA\Post(path: '/api/v1/collaboration/calendar-bindings/{id}/sync-now', operationId: 'collaborationCalendarBindingSyncNow', summary: 'Run the delta synchronisation of a binding now', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The binding and the report of the run')])]
    public function syncNow(string $id, SyncUserCalendarDeltaHandler $handler): JsonResponse
    {
        $binding = $this->own($id);
        $report = $handler->handle(new SyncUserCalendarDeltaCommand((string) $this->tenants->getTenantId(), (string) $binding->id));

        return $this->successResponse(['binding' => CalendarBindingResource::make($binding->refresh())->resolve(), 'report' => $report], $this->dictionary->message('COLLAB_WS.MSG.SYNC_COMPLETED'));
    }

    private function own(string $id): CalendarSyncBinding
    {
        return CalendarSyncBinding::query()->where('user_id', (string) request()->user()?->id)->findOrFail($id);
    }
}
