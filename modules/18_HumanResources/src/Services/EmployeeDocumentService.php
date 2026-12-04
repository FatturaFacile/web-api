<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services;

use App\Models\User;
use App\Services\Privacy\StatutoryRetentionCatalogue;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\HumanResources\Exceptions\HumanResourcesException;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeDocument;

/**
 * The personnel file: documents per employee on the private disk, with a retention date after which they are erased
 * (row and file). Documents flagged with health data (fitness certificates, medical documents) are confidential by
 * construction; the employee sees a document only when HR makes it visible to them.
 */
final class EmployeeDocumentService
{
    /** Document types whose file is versioned: a new file supersedes the former one, which stays for good. */
    public const array VERSIONED_TYPES = ['contract', 'amendment', 'payslip'];

    /**
     * Store an uploaded document of an employee. The file is written before the transaction and removed if it fails.
     *
     * @param  array<string, mixed>  $values  validated metadata
     */
    public function store(Employee $employee, UploadedFile $file, array $values, User $actor): EmployeeDocument
    {
        $disk = self::disk();
        $path = (string) $file->storeAs("tenants/{$employee->tenant_id}/hr/employees/{$employee->id}", Str::uuid().'.'.($file->guessExtension() ?: 'bin'), $disk);
        $documentId = (string) Str::uuid7();

        try {
            return DB::transaction(fn (): EmployeeDocument => EmployeeDocument::create([
                'id' => $documentId,
                'version_group_id' => $documentId,
                'version' => 1,
                'is_current' => true,
                'checksum_sha256' => self::checksum($file),
                'tenant_id' => $employee->tenant_id,
                'employee_id' => $employee->id,
                'document_type' => $values['document_type'],
                'title' => $values['title'],
                'file_path' => $path,
                'original_name' => mb_substr($file->getClientOriginalName(), 0, 255),
                'mime_type' => $file->getMimeType(),
                'size_bytes' => $file->getSize(),
                'issue_date' => $values['issue_date'] ?? null,
                'expiry_date' => $values['expiry_date'] ?? null,
                'retention_until' => $values['retention_until'] ?? null,
                'contains_health_data' => (bool) ($values['contains_health_data'] ?? false),
                'is_confidential' => (bool) ($values['contains_health_data'] ?? false) || (bool) ($values['is_confidential'] ?? true),
                'visible_to_employee' => (bool) ($values['visible_to_employee'] ?? false),
                'status' => 'valid',
                'uploaded_by' => $actor->id,
            ]));
        } catch (\Throwable $exception) {
            Storage::disk($disk)->delete($path);

            throw $exception;
        }
    }

    /**
     * Upload a new version of a contract, amendment or payslip: the former version stays (file and row) and is marked as
     * superseded, the history is never rewritten.
     *
     * @param  array<string, mixed>  $values  optional title, issue_date, expiry_date of the new version
     */
    public function addVersion(EmployeeDocument $current, UploadedFile $file, array $values, User $actor): EmployeeDocument
    {
        if (! in_array($current->document_type, self::VERSIONED_TYPES, true)) {
            throw new HumanResourcesException(__('hcm_master_data.document.not_versioned_type'));
        }

        $disk = self::disk();
        $path = (string) $file->storeAs("tenants/{$current->tenant_id}/hr/employees/{$current->employee_id}", Str::uuid().'.'.($file->guessExtension() ?: 'bin'), $disk);

        try {
            return DB::transaction(function () use ($current, $file, $values, $actor, $path): EmployeeDocument {
                $locked = EmployeeDocument::query()->whereKey($current->id)->lockForUpdate()->firstOrFail();

                if (! $locked->is_current) {
                    throw new HumanResourcesException(__('hcm_master_data.document.not_latest_version'));
                }

                $version = EmployeeDocument::create([
                    'tenant_id' => $locked->tenant_id,
                    'employee_id' => $locked->employee_id,
                    'document_type' => $locked->document_type,
                    'title' => $values['title'] ?? $locked->title,
                    'file_path' => $path,
                    'original_name' => mb_substr($file->getClientOriginalName(), 0, 255),
                    'mime_type' => $file->getMimeType(),
                    'size_bytes' => $file->getSize(),
                    'issue_date' => $values['issue_date'] ?? null,
                    'expiry_date' => $values['expiry_date'] ?? $locked->expiry_date?->toDateString(),
                    'retention_until' => $locked->retention_until?->toDateString(),
                    'contains_health_data' => $locked->contains_health_data,
                    'is_confidential' => $locked->is_confidential,
                    'visible_to_employee' => $locked->visible_to_employee,
                    'status' => 'valid',
                    'uploaded_by' => $actor->id,
                    'version' => $locked->version + 1,
                    'version_group_id' => $locked->version_group_id ?? $locked->id,
                    'supersedes_id' => $locked->id,
                    'is_current' => true,
                    'checksum_sha256' => self::checksum($file),
                ]);

                $locked->forceFill(['is_current' => false, 'version_group_id' => $locked->version_group_id ?? $locked->id])->save();

                return $version;
            });
        } catch (\Throwable $exception) {
            Storage::disk($disk)->delete($path);

            throw $exception;
        }
    }

    /**
     * Every version of the document, oldest first.
     *
     * @return Collection<int, EmployeeDocument>
     */
    public function versions(EmployeeDocument $document): Collection
    {
        $group = $document->version_group_id ?? $document->id;

        return EmployeeDocument::query()->where('employee_id', $document->employee_id)
            ->where(fn ($query) => $query->where('version_group_id', $group)->orWhere('id', $group))
            ->orderBy('version')->get();
    }

    private static function checksum(UploadedFile $file): ?string
    {
        $hash = hash_file('sha256', (string) $file->getRealPath());

        return $hash === false ? null : $hash;
    }

    /**
     * The stored content of a document.
     */
    public function content(EmployeeDocument $document): string
    {
        $disk = Storage::disk(self::disk());

        if (! $disk->exists((string) $document->file_path)) {
            throw new HumanResourcesException('Il file del documento non è disponibile.');
        }

        return (string) $disk->get((string) $document->file_path);
    }

    /**
     * Remove a document before its retention date (soft delete: the row stays for the audit, the file stays until the
     * retention purge).
     */
    public function delete(EmployeeDocument $document): void
    {
        if (in_array($document->document_type, self::VERSIONED_TYPES, true) && ($document->version > 1 || ! $document->is_current)) {
            throw new HumanResourcesException(__('hcm_master_data.document.history_immutable'));
        }

        DB::transaction(static fn () => EmployeeDocument::query()->whereKey($document->id)->lockForUpdate()->firstOrFail()->delete());
    }

    /**
     * Erase the documents of a company whose retention date has passed: file and row are removed for good.
     *
     * @return int the documents erased
     */
    public function purgeExpired(string $tenantId): int
    {
        $erased = 0;

        EmployeeDocument::withoutGlobalScopes()->withTrashed()
            ->where('tenant_id', $tenantId)
            ->whereNotNull('retention_until')
            ->whereDate('retention_until', '<', now()->toDateString())
            ->orderBy('id')
            ->lazyById(200)
            ->each(function (EmployeeDocument $document) use (&$erased): void {
                if (self::holdUntilStatutoryEnd($document)) {
                    return;
                }

                DB::transaction(static function () use ($document): void {
                    Storage::disk(self::disk())->delete((string) $document->file_path);
                    $document->forceDelete();
                });
                $erased++;
            });

        return $erased;
    }

    /**
     * Last day a payslip or a contract must be kept: the end of its statutory period, counted from the end of the year of
     * its issue date, or of its creation when it has none. Null for the other types, which follow their retention date.
     */
    public static function statutoryRetentionEnd(?string $documentType, ?CarbonInterface $issueDate, ?CarbonInterface $createdAt): ?CarbonImmutable
    {
        $retention = StatutoryRetentionCatalogue::retentionForDocumentType($documentType);

        return $retention === null ? null : StatutoryRetentionCatalogue::retentionEndsAt($retention, $issueDate ?? $createdAt);
    }

    /**
     * Keep a payslip or a contract whose statutory period is still running, whatever retention date was set on it, and
     * move that date to the end of the period so the purge does not pick the document up again before then.
     *
     * @return bool true when the document is held
     */
    private static function holdUntilStatutoryEnd(EmployeeDocument $document): bool
    {
        $retention = StatutoryRetentionCatalogue::retentionForDocumentType($document->document_type);

        if ($retention === null || ! StatutoryRetentionCatalogue::isUnderRetention($retention, $document->issue_date ?? $document->created_at)) {
            return false;
        }

        $heldUntil = self::statutoryRetentionEnd($document->document_type, $document->issue_date, $document->created_at);

        if ($heldUntil !== null) {
            $document->update(['retention_until' => $heldUntil->toDateString()]);
        }

        return true;
    }

    private static function disk(): string
    {
        return (string) config('filesystems.private_disk', config('filesystems.default', 'local'));
    }
}
