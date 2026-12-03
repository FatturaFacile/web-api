<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use App\Models\User;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Http\UploadedFile;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\Documents\Exceptions\DuplicateDocumentException;
use Modules\Documents\Exceptions\StorageQuotaExceededException;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentVersion;
use Symfony\Component\HttpKernel\Exception\NotFoundHttpException;

/**
 * The digital dossier (fascicolo digitale) of a business record: every document linked to a customer, supplier, order,
 * project, employee, quote or invoice, listed, summarised and fed from one place. A dossier is not a table of its own:
 * it is the set of documents linked to the record, so the central archive and the dossier always agree.
 */
final readonly class EntityDossier
{
    /**
     * Inject the collaborators.
     */
    public function __construct(
        private DocumentAccess $access,
        private DocumentLibrary $library,
        private DocumentLinkRegistry $links,
        private DocumentSearch $search,
        private DocumentSignatureStatus $signatures,
    ) {}

    /**
     * Entity types that can hold a dossier, with their alias.
     *
     * @return list<string>
     */
    public function entityTypes(): array
    {
        return array_keys($this->links->targets());
    }

    /**
     * The record of the dossier, or 404 when it is unknown, of another company or generic.
     *
     * @throws NotFoundHttpException
     */
    public function record(string $alias, string $id): Model
    {
        return $this->links->resolve($alias, $id) ?? throw new NotFoundHttpException(__('documents_errors.dossier.record_not_found'));
    }

    /**
     * Documents of the dossier the caller can see, with the search filters of the library.
     *
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, DmsDocument>
     */
    public function documents(string $alias, string $id, array $filters, User $user): LengthAwarePaginator
    {
        $this->record($alias, $id);

        return $this->search->search([...$filters, 'linkable_type' => $alias, 'linkable_id' => $id], $user);
    }

    /**
     * Totals of the dossier: documents by category, bytes, confidential and signed counts.
     *
     * @return array{record: array{type: string, id: string}, document_count: int, total_bytes: int, confidential_count: int, signed_count: int, pending_signature_count: int, by_type: array<string, int>, last_activity_at: ?string}
     */
    public function summary(string $alias, string $id, User $user): array
    {
        $this->record($alias, $id);

        $documents = $this->access->restrict(DmsDocument::query(), $user)
            ->whereHas('links', fn ($links) => $links->where('linkable_type', $alias)->where('linkable_id', $id))
            ->get(['id', 'document_type', 'current_version', 'is_confidential', 'updated_at']);

        $sizes = DmsDocumentVersion::query()
            ->whereIn('document_id', $documents->pluck('id'))
            ->get(['document_id', 'version_number', 'size'])
            ->mapWithKeys(static fn (DmsDocumentVersion $version): array => ["{$version->document_id}#{$version->version_number}" => (int) $version->size]);

        $bytes = 0;

        foreach ($documents as $document) {
            $bytes += $sizes->get("{$document->id}#{$document->current_version}", 0);
        }

        $states = $this->signatures->forDocuments($documents->pluck('id'));

        return [
            'record' => ['type' => $alias, 'id' => $id],
            'document_count' => $documents->count(),
            'total_bytes' => $bytes,
            'confidential_count' => $documents->where('is_confidential', true)->count(),
            'signed_count' => collect($states)->where('status', 'signed')->count(),
            'pending_signature_count' => collect($states)->where('status', 'pending')->count(),
            'by_type' => $documents->groupBy(static fn (DmsDocument $document): string => (string) ($document->document_type ?? 'other'))->map->count()->all(),
            'last_activity_at' => $documents->max('updated_at')?->toIso8601String(),
        ];
    }

    /**
     * Stores the files as new documents linked to the record. Each file answers on its own, so one duplicate or one
     * failure does not lose the rest of a batch: `created`, `duplicate` (already stored) or `quota_exceeded`.
     *
     * @param  list<UploadedFile>  $files
     * @param  array{document_type?: ?string, folder_id?: ?string, is_confidential?: bool, tag_ids?: list<string>, comment?: ?string, allow_duplicate?: bool}  $options
     * @return list<array{file_name: string, status: string, document_id: ?string, existing_document_id: ?string, message: ?string}>
     */
    public function upload(string $alias, string $id, array $files, array $options, User $user): array
    {
        $this->record($alias, $id);
        $results = [];

        foreach ($files as $file) {
            $name = $file->getClientOriginalName();

            try {
                $document = $this->library->create(
                    [
                        'title' => pathinfo($name, PATHINFO_FILENAME) ?: $name,
                        'document_type' => $options['document_type'] ?? null,
                        'folder_id' => $options['folder_id'] ?? null,
                        'is_confidential' => (bool) ($options['is_confidential'] ?? false),
                    ],
                    $file,
                    $options['comment'] ?? null,
                    (bool) ($options['allow_duplicate'] ?? false),
                    $options['tag_ids'] ?? [],
                    $user,
                    ['source' => 'web']
                );
                $this->library->link($document, $alias, $id, $user);
                $results[] = ['file_name' => $name, 'status' => 'created', 'document_id' => (string) $document->id, 'existing_document_id' => null, 'message' => null];
            } catch (DuplicateDocumentException $exception) {
                $results[] = ['file_name' => $name, 'status' => 'duplicate', 'document_id' => null, 'existing_document_id' => $exception->existingDocumentId, 'message' => $exception->getMessage()];
            } catch (StorageQuotaExceededException $exception) {
                $results[] = ['file_name' => $name, 'status' => 'quota_exceeded', 'document_id' => null, 'existing_document_id' => null, 'message' => $exception->getMessage()];
            }
        }

        return $results;
    }
}
