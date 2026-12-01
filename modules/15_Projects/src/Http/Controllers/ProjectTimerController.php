<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Projects\Commands\DiscardProjectTimerCommand;
use Modules\Projects\Commands\PauseProjectTimerCommand;
use Modules\Projects\Commands\ResumeProjectTimerCommand;
use Modules\Projects\Commands\StartProjectTimerCommand;
use Modules\Projects\Commands\StopProjectTimerCommand;
use Modules\Projects\Http\Requests\StartProjectTimerRequest;
use Modules\Projects\Http\Requests\StopProjectTimerRequest;
use Modules\Projects\Http\Resources\ActiveProjectTimerResource;
use Modules\Projects\Http\Resources\ProjectTimesheetResource;
use Modules\Projects\Services\Timesheets\ProjectTimerService;
use OpenApi\Attributes as OA;

/**
 * The live project timer of the caller (Mod 080): one running timer per person.
 */
final class ProjectTimerController extends Controller
{
    public function __construct(private readonly ProjectTimerService $timers) {}

    /**
     * The running timer, or null when none runs.
     */
    #[OA\Get(path: '/api/v1/projects/timesheets/timer', operationId: 'projectsTimerShow', summary: 'Active project timer', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        responses: [new OA\Response(response: 200, description: 'The timer or null')])]
    public function show(Request $request): JsonResponse
    {
        $timer = $this->timers->current($this->me($request));

        return response()->json(['data' => $timer === null ? null : new ActiveProjectTimerResource($timer->loadMissing(['project', 'wbsNode']))]);
    }

    /**
     * Starts a timer; a running one is stopped and logged first.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/timer/start', operationId: 'projectsTimerStart', summary: 'Start the project timer', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsStartProjectTimerRequest')),
        responses: [new OA\Response(response: 201, description: 'Timer started'), new OA\Response(response: 409, description: 'The project is closed'), new OA\Response(response: 422, description: 'Validation error')])]
    public function start(StartProjectTimerRequest $request): JsonResponse
    {
        $data = $request->validated();

        $result = $this->timers->start(new StartProjectTimerCommand(
            employeeId: $this->me($request),
            projectId: $data['project_id'],
            wbsNodeId: $data['wbs_node_id'] ?? null,
            ticketId: $data['ticket_id'] ?? null,
            activityTypeCode: $data['activity_type_code'],
            isBillable: (bool) $data['is_billable'],
            description: $data['description'] ?? null,
        ));

        return response()->json([
            'message' => 'Timer started',
            'data' => [
                ...(new ActiveProjectTimerResource($result['timer']->loadMissing(['project', 'wbsNode'])))->resolve($request),
                'stopped_entry' => $result['stopped_entry'] === null ? null : new ProjectTimesheetResource($result['stopped_entry']),
            ],
        ], 201);
    }

    #[OA\Post(path: '/api/v1/projects/timesheets/timer/pause', operationId: 'projectsTimerPause', summary: 'Pause the project timer', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        responses: [new OA\Response(response: 200, description: 'Timer paused'), new OA\Response(response: 409, description: 'No running timer')])]
    public function pause(Request $request): JsonResponse
    {
        $timer = $this->timers->pause(new PauseProjectTimerCommand($this->me($request)));

        return response()->json(['data' => new ActiveProjectTimerResource($timer->loadMissing(['project', 'wbsNode']))]);
    }

    #[OA\Post(path: '/api/v1/projects/timesheets/timer/resume', operationId: 'projectsTimerResume', summary: 'Resume the project timer', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        responses: [new OA\Response(response: 200, description: 'Timer resumed'), new OA\Response(response: 409, description: 'No paused timer')])]
    public function resume(Request $request): JsonResponse
    {
        $timer = $this->timers->resume(new ResumeProjectTimerCommand($this->me($request)));

        return response()->json(['data' => new ActiveProjectTimerResource($timer->loadMissing(['project', 'wbsNode']))]);
    }

    /**
     * Stops the timer and logs its time in the week.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/timer/stop', operationId: 'projectsTimerStop', summary: 'Stop the project timer', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsStopProjectTimerRequest')),
        responses: [new OA\Response(response: 200, description: 'Logged entry'), new OA\Response(response: 409, description: 'No timer or the week is locked')])]
    public function stop(StopProjectTimerRequest $request): JsonResponse
    {
        $entry = $this->timers->stop(new StopProjectTimerCommand($this->me($request), $request->validated('description')));

        return response()->json(['data' => ['entry' => new ProjectTimesheetResource($entry), 'timer' => null]]);
    }

    /**
     * Throws the timer away without logging anything.
     */
    #[OA\Delete(path: '/api/v1/projects/timesheets/timer', operationId: 'projectsTimerDiscard', summary: 'Discard the project timer', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        responses: [new OA\Response(response: 200, description: 'Timer discarded'), new OA\Response(response: 409, description: 'No running timer')])]
    public function discard(Request $request): JsonResponse
    {
        $this->timers->discard(new DiscardProjectTimerCommand($this->me($request)));

        return response()->json(['message' => 'Timer discarded', 'data' => null]);
    }

    private function me(Request $request): string
    {
        return (string) $request->user()?->getKey();
    }
}
