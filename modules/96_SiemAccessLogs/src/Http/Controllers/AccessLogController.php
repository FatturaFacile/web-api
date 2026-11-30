<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SiemAccessLogs\Application\Queries\GetSecurityDashboardHandler;
use Modules\SiemAccessLogs\Application\Queries\SearchAccessLogsWithAnomalyFilterHandler;
use Modules\SiemAccessLogs\Application\Queries\SearchAccessLogsWithAnomalyFilterQuery;
use Modules\SiemAccessLogs\Application\Services\ChainVerifier;
use Modules\SiemAccessLogs\Application\Services\UserDirectory;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Http\Controllers\Concerns\InteractsWithSiem;
use Modules\SiemAccessLogs\Http\Requests\AccessLogSearchRequest;
use Modules\SiemAccessLogs\Http\Requests\PersonalDataJournalRequest;
use Modules\SiemAccessLogs\Http\Requests\SessionListRequest;
use Modules\SiemAccessLogs\Http\Resources\AccessLogResource;
use Modules\SiemAccessLogs\Http\Resources\PersonalDataJournalResource;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;
use OpenApi\Attributes as OA;

/**
 * Access audit log, its anomalies and hash chain verification, the KPI dashboard and the personal data journal.
 */
final class AccessLogController extends Controller
{
    use ApiResponse;
    use InteractsWithSiem;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/security/dashboard', operationId: 'siemDashboard', summary: 'KPIs of the last 24 hours and the origins of the sign-ins', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(SessionListRequest $request, GetSecurityDashboardHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle($this->tenantId()), $this->message('dashboard'));
    }

    #[OA\Get(path: '/api/v1/security/access-logs', operationId: 'siemAccessLogsIndex', summary: 'Search the access audit log (range, event, user, ip, country, platform, administrator actions, anomaly)', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Access log')])]
    public function index(AccessLogSearchRequest $request, SearchAccessLogsWithAnomalyFilterHandler $handler, UserDirectory $directory): JsonResponse
    {
        $page = $handler->handle(new SearchAccessLogsWithAnomalyFilterQuery(
            tenantId: $this->tenantId(),
            from: $this->date($request->validated('from')),
            to: $this->date($request->validated('to'), true),
            eventType: AccessEventType::tryFrom((string) $request->validated('event_type')),
            userId: $request->validated('user_id'),
            ipAddress: $request->validated('ip_address'),
            countryCode: $request->validated('country_code'),
            platform: ClientPlatform::tryFrom((string) $request->validated('client_platform')),
            sysadminOnly: (bool) $request->validated('sysadmin_only', false),
            anomaly: AccessAnomaly::tryFrom((string) $request->validated('anomaly')),
            anyAnomaly: (bool) $request->validated('anomalies_only', false),
            page: (int) ($request->validated('page') ?? 1),
            perPage: (int) ($request->validated('per_page') ?? 25),
        ));

        $users = $directory->lookup($page->getCollection()->pluck('user_id'));
        $items = $page->getCollection()->map(fn (UserAccessLog $log): AccessLogResource => new AccessLogResource($log, $users[$log->user_id] ?? null));

        return $this->paged($page, $items);
    }

    #[OA\Get(path: '/api/v1/security/access-logs/verify-chain', operationId: 'siemAccessLogsVerifyChain', summary: 'Verifies the SHA-256 hash chain of the access log and of the personal data journal', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Verification')])]
    public function verifyChain(SessionListRequest $request, ChainVerifier $verifier): JsonResponse
    {
        $tenantId = $this->tenantId();

        return $this->successResponse([
            'access_log' => $verifier->verify(UserAccessLog::class, $tenantId),
            'personal_data_journal' => $verifier->verify(PersonalDataAccessAuditLog::class, $tenantId),
        ], $this->message('chain_verified'));
    }

    #[OA\Get(path: '/api/v1/security/personal-data-journal', operationId: 'siemPersonalDataJournal', summary: 'Journal of reads, changes, deletions and exports of personal data (nLPD / OFDo art. 4)', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Journal')])]
    public function journal(PersonalDataJournalRequest $request, UserDirectory $directory): JsonResponse
    {
        $page = PersonalDataAccessAuditLog::query()
            ->forTenant($this->tenantId())
            ->when($request->validated('from') !== null, fn ($q) => $q->where('occurred_at', '>=', $this->date($request->validated('from'))))
            ->when($request->validated('to') !== null, fn ($q) => $q->where('occurred_at', '<=', $this->date($request->validated('to'), true)))
            ->when($request->validated('entity_type') !== null, fn ($q) => $q->where('subject_entity_type', $request->validated('entity_type')))
            ->when($request->validated('actor_user_id') !== null, fn ($q) => $q->where('actor_user_id', $request->validated('actor_user_id')))
            ->when(DataAccessAction::tryFrom((string) $request->validated('action')) !== null, fn ($q) => $q->where('action', $request->validated('action')))
            ->orderByDesc('occurred_at')->orderByDesc('chain_sequence')
            ->paginate((int) ($request->validated('per_page') ?? 25), ['*'], 'page', (int) ($request->validated('page') ?? 1));

        $actors = $directory->lookup($page->getCollection()->pluck('actor_user_id'));
        $items = $page->getCollection()->map(fn (PersonalDataAccessAuditLog $log): PersonalDataJournalResource => new PersonalDataJournalResource($log, $actors[$log->actor_user_id] ?? null));

        return $this->paged($page, $items);
    }
}
