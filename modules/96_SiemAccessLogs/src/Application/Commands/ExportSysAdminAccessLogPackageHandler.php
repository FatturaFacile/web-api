<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use App\Services\Audit\AuditChainCryptoService;
use App\Services\Security\CsvFormulaNeutralizer;
use Illuminate\Support\Carbon;
use Modules\SiemAccessLogs\Application\Services\ChainVerifier;
use Modules\SiemAccessLogs\Application\Services\ComplianceStrategyRegistry;
use Modules\SiemAccessLogs\Application\Services\PersonalDataAccessJournal;
use Modules\SiemAccessLogs\Domain\Compliance\ComplianceAuditStrategyInterface;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;

/**
 * Builds the tamper-evident inspection package: the administrator access log (JSON and CSV), the personal data journal when the regime asks for it,
 * the verification of the hash chains, a printable report and a manifest with the SHA-256 of every file, signed with the audit HMAC key. An inspector
 * recomputes the hashes of the files, the signature of the manifest and, with the chain proof (head hash, record count), the integrity of the log.
 * The export is journaled in the access log.
 */
final class ExportSysAdminAccessLogPackageHandler
{
    public function __construct(
        private readonly ComplianceStrategyRegistry $registry,
        private readonly ChainVerifier $verifier,
        private readonly AuditChainCryptoService $crypto,
        private readonly PersonalDataAccessJournal $journal,
    ) {}

    /**
     * @return array{filename: string, jurisdiction: string, regulation: string, manifest: array<string, mixed>, files: array<string, string>}
     */
    public function handle(ExportSysAdminAccessLogPackageCommand $command): array
    {
        $strategy = $this->registry->for($command->jurisdiction);
        $limit = (int) config('siem.export.max_rows', 50000);

        $accessLogs = UserAccessLog::query()
            ->forTenant($command->tenantId)
            ->when($command->administratorAccessOnly, fn ($query) => $query->where(fn ($q) => $q->where('is_sysadmin_action', true)->orWhere('event_type', AccessEventType::ImpossibleTravelAlert->value)))
            ->when($command->from !== null, fn ($query) => $query->where('occurred_at', '>=', $command->from))
            ->when($command->to !== null, fn ($query) => $query->where('occurred_at', '<=', $command->to))
            ->orderBy('chain_sequence')
            ->limit($limit)
            ->get();

        $accessRows = $accessLogs->map(fn (UserAccessLog $log): array => $log->chainPayload() + ['previous_hash' => $log->previous_hash, 'immutable_hash' => $log->immutable_hash])->all();
        $accessChain = $this->verifier->verify(UserAccessLog::class, $command->tenantId);
        $firstAt = UserAccessLog::query()->forTenant($command->tenantId)->min('occurred_at');
        $monthsCovered = $firstAt === null ? 0 : (int) floor(Carbon::parse((string) $firstAt, 'UTC')->diffInMonths(now(), true));

        $files = [
            'access-log.json' => $this->crypto->canonicalJson($accessRows),
            'access-log.csv' => $this->csv($accessRows),
        ];

        $verification = ['access_log' => $accessChain];
        $journalRows = [];

        if ($strategy->coversPersonalDataJournal()) {
            $journal = PersonalDataAccessAuditLog::query()
                ->forTenant($command->tenantId)
                ->when($command->from !== null, fn ($query) => $query->where('occurred_at', '>=', $command->from))
                ->when($command->to !== null, fn ($query) => $query->where('occurred_at', '<=', $command->to))
                ->orderBy('chain_sequence')->limit($limit)->get();
            $journalRows = $journal->map(fn (PersonalDataAccessAuditLog $log): array => $log->chainPayload() + ['previous_hash' => $log->previous_hash, 'immutable_hash' => $log->immutable_hash])->all();
            $files['personal-data-journal.json'] = $this->crypto->canonicalJson($journalRows);
            $verification['personal_data_journal'] = $this->verifier->verify(PersonalDataAccessAuditLog::class, $command->tenantId);
        }

        $files['chain-verification.json'] = $this->crypto->canonicalJson($verification);
        $retention = ['required_months' => $strategy->minimumRetentionMonths(), 'covered_months' => $monthsCovered, 'satisfied' => $strategy->isRetentionSatisfied($monthsCovered)];
        $files['report.html'] = $this->report($strategy, $command, count($accessRows), count($journalRows), $verification, $retention);

        $generatedAt = now()->utc();
        $manifest = [
            'generator' => 'FatturaFacile SIEM',
            'jurisdiction' => $strategy->jurisdiction(),
            'regulation' => $strategy->regulation(),
            'tenant_id' => $command->tenantId,
            'generated_at' => $generatedAt->format('Y-m-d\TH:i:s\Z'),
            'range' => ['from' => $command->from?->toIso8601String(), 'to' => $command->to?->toIso8601String()],
            'record_counts' => ['access_log' => count($accessRows), 'personal_data_journal' => count($journalRows)],
            'chain' => ['access_log_head_hash' => $accessChain['head_hash'], 'access_log_status' => $accessChain['status'], 'access_log_records' => $accessChain['checked']],
            'retention' => $retention,
            'files' => array_map(fn (string $content): array => ['sha256' => hash('sha256', $content), 'bytes' => strlen($content)], $files),
        ];
        $manifest['signature'] = ['algorithm' => 'HMAC-SHA256', 'value' => $this->crypto->sign($this->crypto->canonicalJson($manifest))];

        $this->journal->record($command->tenantId, $command->actorUserId, 'SysAdminAccessLogPackage', null, DataAccessAction::Export, request()->ip());

        return [
            'filename' => 'siem-'.strtolower($strategy->jurisdiction()).'-access-log-'.$generatedAt->format('Ymd-His').'.json',
            'jurisdiction' => $strategy->jurisdiction(),
            'regulation' => $strategy->regulation(),
            'manifest' => $manifest,
            'files' => $files,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function csv(array $rows): string
    {
        $columns = ['chain_sequence', 'occurred_at', 'event_type', 'anomaly', 'user_id', 'email_attempted', 'ip_address', 'geo_country_code', 'geo_city', 'client_platform', 'is_sysadmin_action', 'immutable_hash'];
        $handle = fopen('php://temp', 'r+');
        fputcsv($handle, $columns, ',', '"', '\\');

        foreach ($rows as $row) {
            fputcsv($handle, CsvFormulaNeutralizer::row(array_map(fn (string $column): mixed => is_bool($row[$column] ?? null) ? ($row[$column] ? '1' : '0') : ($row[$column] ?? ''), $columns)), ',', '"', '\\');
        }

        rewind($handle);

        return (string) stream_get_contents($handle);
    }

    /**
     * @param  array<string, array<string, mixed>>  $verification
     * @param  array<string, mixed>  $retention
     */
    private function report(ComplianceAuditStrategyInterface $strategy, ExportSysAdminAccessLogPackageCommand $command, int $accessCount, int $journalCount, array $verification, array $retention): string
    {
        $rows = '';

        foreach ($verification as $name => $result) {
            $rows .= '<tr><td>'.e($name).'</td><td>'.e((string) $result['status']).'</td><td>'.e((string) $result['checked']).'</td><td><code>'.e((string) ($result['head_hash'] ?? '')).'</code></td></tr>';
        }

        return '<!doctype html><html><head><meta charset="utf-8"><title>SIEM audit report</title></head><body>'
            .'<h1>'.e($strategy->regulation()).'</h1>'
            .'<p>Tenant: '.e($command->tenantId).' - Jurisdiction: '.e($strategy->jurisdiction()).' - Generated: '.e(now()->utc()->toIso8601String()).'</p>'
            .'<p>Access log records: '.$accessCount.' - Personal data journal records: '.$journalCount.'</p>'
            .'<p>Retention: '.e((string) $retention['covered_months']).' of '.e((string) $retention['required_months']).' required months ('.($retention['satisfied'] ? 'satisfied' : 'not yet satisfied').')</p>'
            .'<table border="1" cellpadding="4"><tr><th>Chain</th><th>Status</th><th>Records</th><th>Head hash (SHA-256)</th></tr>'.$rows.'</table>'
            .'<p>Chain rule: immutable_hash = SHA256(previous_hash + canonical payload). The signed manifest lists the SHA-256 of every file.</p>'
            .'</body></html>';
    }
}
