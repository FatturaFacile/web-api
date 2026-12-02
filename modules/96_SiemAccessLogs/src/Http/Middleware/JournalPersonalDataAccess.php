<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Middleware;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Application\Services\PersonalDataAccessJournal;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Symfony\Component\HttpFoundation\Response;
use Throwable;

/**
 * Automatic journal of Read / Update / Delete / Export of sensitive personal data (nLPD / OFDo art. 4). The resources to journal are configured in
 * `siem.personal_data_routes` (path segment under `api/v1` => entity type). The entry is written after the response is sent, only for a successful
 * response of an authenticated user, and a failure of the journal never changes the response.
 */
final class JournalPersonalDataAccess
{
    public function __construct(private readonly PersonalDataAccessJournal $journal, private readonly TenantContext $tenantContext) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        return $next($request);
    }

    public function terminate(Request $request, Response $response): void
    {
        try {
            $user = $request->user();
            $tenantId = $this->tenantContext->getTenantId();

            if (! $user instanceof User || $tenantId === null || $response->getStatusCode() >= 400 || ! (bool) config('siem.enabled', true)) {
                return;
            }

            $resolved = $this->resolve($request);

            if ($resolved === null) {
                return;
            }

            [$entityType, $entityId, $action] = $resolved;
            $this->journal->record($tenantId, (string) $user->getKey(), $entityType, $entityId, $action, $request->ip(), $request->header('traceparent'));
        } catch (Throwable $e) {
            report($e);
        }
    }

    /**
     * @return array{0: string, 1: string|null, 2: DataAccessAction}|null
     */
    public function resolve(Request $request): ?array
    {
        $segments = explode('/', trim($request->path(), '/'));

        if (count($segments) < 3 || $segments[0] !== 'api' || $segments[1] !== 'v1') {
            return null;
        }

        $entityType = ((array) config('siem.personal_data_routes', []))[$segments[2]] ?? null;

        if (! is_string($entityType)) {
            return null;
        }

        $rest = array_slice($segments, 3);
        $entityId = collect($rest)->first(fn (string $segment): bool => preg_match('/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i', $segment) === 1);
        $isExport = collect($rest)->contains(fn (string $segment): bool => str_contains(strtolower($segment), 'export')) || strtolower((string) $request->query('format')) === 'export';

        $action = match (true) {
            $isExport => DataAccessAction::Export,
            $request->isMethod('GET') || $request->isMethod('HEAD') => DataAccessAction::Read,
            $request->isMethod('PUT') || $request->isMethod('PATCH') => DataAccessAction::Update,
            $request->isMethod('DELETE') => DataAccessAction::Delete,
            default => null,
        };

        return $action === null ? null : [$entityType, $entityId, $action];
    }
}
