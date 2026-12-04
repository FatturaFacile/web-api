<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Queries\AuditLogQuery;
use Modules\AiGovernance\Application\Services\AiAuditLogger;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Resources\AuditLogResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Transparency register of the AI executions (EU AI Act, nLPD): search, detail, hash chain verification and export.
 */
final class AuditLogController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Get(path: '/api/v1/ai-governance/audit-logs', operationId: 'aiGovernanceAuditIndex', summary: 'Register of the AI executions (filters: status, hitl_status, feature_code, data_sensitivity_class, provider_used, user_id, requires_hitl, from, to, q)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function index(AuditLogQuery $query): JsonResponse
    {
        $this->can('view');

        return $this->paged($query->paginate($this->tenantId(), $this->filters(), $this->perPage()), AuditLogResource::class);
    }

    #[OA\Get(path: '/api/v1/ai-governance/audit-logs/verify', operationId: 'aiGovernanceAuditVerify', summary: 'Recompute the hash chain of the register', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Chain verification')])]
    public function verify(AiAuditLogger $logger): JsonResponse
    {
        $this->can('view');

        return $this->successResponse($logger->verify($this->tenantId()), $this->message('chain_verified'));
    }

    #[OA\Get(path: '/api/v1/ai-governance/audit-logs/export', operationId: 'aiGovernanceAuditExport', summary: 'Export of the register for EU AI Act and nLPD inspections (format=csv|json, same filters as the list)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'CSV file or JSON rows')])]
    public function export(AuditLogQuery $query, AiAuditLogger $logger): StreamedResponse|JsonResponse
    {
        $this->can('view');
        $tenantId = $this->tenantId();
        $filters = $this->filters();

        if (($filters['format'] ?? 'csv') === 'json') {
            $rows = [];

            foreach ($query->exportRows($tenantId, $filters) as $row) {
                $rows[] = array_combine($query->exportColumns(), $row);

                if (count($rows) >= 10000) {
                    break;
                }
            }

            return $this->successResponse(['chain' => $logger->verify($tenantId), 'rows' => $rows], $this->message('exported'));
        }

        return response()->streamDownload(static function () use ($query, $tenantId, $filters): void {
            $out = fopen('php://output', 'w');

            if ($out === false) {
                return;
            }

            fputcsv($out, $query->exportColumns(), ',', '"', '\\');

            foreach ($query->exportRows($tenantId, $filters) as $row) {
                fputcsv($out, $row, ',', '"', '\\');
            }

            fclose($out);
        }, 'ai-audit-register-'.now()->format('Ymd-His').'.csv', ['Content-Type' => 'text/csv; charset=UTF-8']);
    }

    #[OA\Get(path: '/api/v1/ai-governance/audit-logs/{id}', operationId: 'aiGovernanceAuditShow', summary: 'A record of the register with its redacted prompt and response', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function show(string $id, AuditLogQuery $query): JsonResponse
    {
        $this->can('view');

        return $this->successResponse(new AuditLogResource($query->find($this->tenantId(), $id)), $this->message('loaded'));
    }
}
