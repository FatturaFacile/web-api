<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use App\Models\User;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentLink;

/**
 * Full-text search of the library: keywords match the title, description, type, tags, file names, metadata and the OCR
 * text of the current version, combined with filters on the linked entity, category, tags, date range, signature state
 * and origin. Visibility (role, folder, confidentiality) and tenant isolation come from DocumentAccess, so a result never
 * leaks what the caller cannot open. The match is a portable `LIKE` on lowercase text (SQLite and PostgreSQL alike).
 */
final readonly class DocumentSearch
{
    private const int SnippetRadius = 90;

    /**
     * Inject the collaborators.
     */
    public function __construct(
        private DocumentAccess $access,
        private DocumentSignatureStatus $signatures,
        private DocumentLinkRegistry $links,
    ) {}

    /**
     * @param  array{q?: ?string, linkable_type?: ?string, linkable_id?: ?string, document_type?: ?string, tags?: list<string>|null, folder_id?: ?string, date_from?: ?string, date_to?: ?string, signature_status?: ?string, source?: ?string, confidential?: ?bool, per_page?: ?int}  $filters
     * @return LengthAwarePaginator<int, DmsDocument>
     */
    public function search(array $filters, User $user): LengthAwarePaginator
    {
        $terms = $this->terms((string) ($filters['q'] ?? ''));

        $query = $this->access->restrict(DmsDocument::query(), $user)
            ->with(['tags', 'folder', 'latestVersion.ocrJob', 'links'])
            ->when($terms !== [], fn (Builder $builder) => $this->matchTerms($builder, $terms))
            ->when(filled($filters['linkable_id'] ?? null), fn (Builder $builder) => $builder->whereHas('links', fn ($links) => $links
                ->where('linkable_id', $filters['linkable_id'])
                ->when(filled($filters['linkable_type'] ?? null), fn ($typed) => $typed->where('linkable_type', $filters['linkable_type']))))
            ->when(blank($filters['linkable_id'] ?? null) && filled($filters['linkable_type'] ?? null), fn (Builder $builder) => $builder->whereHas('links', fn ($links) => $links->where('linkable_type', $filters['linkable_type'])))
            ->when(filled($filters['document_type'] ?? null), fn (Builder $builder) => $builder->where('document_type', $filters['document_type']))
            ->when(filled($filters['folder_id'] ?? null), fn (Builder $builder) => $builder->where('folder_id', $filters['folder_id']))
            ->when(filled($filters['source'] ?? null), fn (Builder $builder) => $builder->where('source', $filters['source']))
            ->when(filled($filters['date_from'] ?? null), fn (Builder $builder) => $builder->whereDate('dms_documents.created_at', '>=', $filters['date_from']))
            ->when(filled($filters['date_to'] ?? null), fn (Builder $builder) => $builder->whereDate('dms_documents.created_at', '<=', $filters['date_to']))
            ->when(isset($filters['confidential']), fn (Builder $builder) => $builder->where('is_confidential', (bool) $filters['confidential']));

        foreach (array_filter((array) ($filters['tags'] ?? [])) as $tag) {
            $query->whereHas('tags', fn ($tags) => $tags->whereRaw('lower(name) = lower(?)', [(string) $tag]));
        }

        $this->filterBySignature($query, $filters['signature_status'] ?? null);

        $page = $query->latest('dms_documents.created_at')->paginate(min(100, max(5, (int) ($filters['per_page'] ?? 25))));

        $states = $this->signatures->forDocuments($page->getCollection()->pluck('id'));

        $page->getCollection()->each(function (DmsDocument $document) use ($terms, $states): void {
            $document->setAttribute('signature_info', $states[(string) $document->id] ?? null);
            $document->setAttribute('search_snippet', $terms === [] ? null : $this->snippet($document, $terms));
            $document->setAttribute('link_labels', $document->links->map(fn (DmsDocumentLink $link): array => $this->links->describe($link))->all());
        });

        return $page;
    }

    /**
     * @return list<string>
     */
    public function terms(string $query): array
    {
        return array_values(array_unique(array_map(
            static fn (string $word): string => mb_strtolower($word),
            preg_split('/\s+/', trim($query), -1, PREG_SPLIT_NO_EMPTY) ?: []
        )));
    }

    /**
     * A short excerpt around the first match, with the ranges to highlight inside it. The OCR text comes first: that is
     * what the user cannot see in the list.
     *
     * @param  list<string>  $terms
     * @return array{source: string, text: string, ranges: list<array{start: int, length: int}>}|null
     */
    public function snippet(DmsDocument $document, array $terms): ?array
    {
        $sources = [
            'ocr' => (string) $document->ocr_text,
            'title' => (string) $document->title,
            'description' => (string) $document->description,
            'metadata' => implode(' ', collect($document->metadata ?? [])->flatten()->filter(static fn (mixed $value): bool => is_scalar($value))->map(static fn (mixed $value): string => (string) $value)->all()),
        ];

        foreach ($sources as $source => $text) {
            $lower = mb_strtolower($text);
            $first = null;

            foreach ($terms as $term) {
                $position = mb_strpos($lower, $term);

                if ($position !== false && ($first === null || $position < $first)) {
                    $first = $position;
                }
            }

            if ($first === null) {
                continue;
            }

            $start = max(0, $first - self::SnippetRadius);
            $excerpt = mb_substr($text, $start, self::SnippetRadius * 2 + 20);
            $excerpt = preg_replace('/\s+/u', ' ', $excerpt) ?? $excerpt;
            $prefix = $start > 0 ? '… ' : '';
            $suffix = $start + mb_strlen($excerpt) < mb_strlen($text) ? ' …' : '';
            $shown = $prefix.$excerpt.$suffix;

            return ['source' => $source, 'text' => $shown, 'ranges' => $this->ranges($shown, $terms)];
        }

        return null;
    }

    /**
     * @param  list<string>  $terms
     * @return list<array{start: int, length: int}>
     */
    private function ranges(string $text, array $terms): array
    {
        $lower = mb_strtolower($text);
        $ranges = [];

        foreach ($terms as $term) {
            $offset = 0;

            while (($position = mb_strpos($lower, $term, $offset)) !== false) {
                $ranges[] = ['start' => $position, 'length' => mb_strlen($term)];
                $offset = $position + max(1, mb_strlen($term));
            }
        }

        usort($ranges, static fn (array $a, array $b): int => $a['start'] <=> $b['start']);

        return $ranges;
    }

    /**
     * @param  Builder<DmsDocument>  $query
     * @param  list<string>  $terms
     * @return Builder<DmsDocument>
     */
    private function matchTerms(Builder $query, array $terms): Builder
    {
        foreach ($terms as $word) {
            $needle = '%'.str_replace(['!', '%', '_'], ['!!', '!%', '!_'], $word).'%';

            $query->where(static fn (Builder $inner): Builder => $inner
                ->whereRaw("LOWER(dms_documents.title) LIKE ? ESCAPE '!'", [$needle])
                ->orWhereRaw("LOWER(COALESCE(dms_documents.description, '')) LIKE ? ESCAPE '!'", [$needle])
                ->orWhereRaw("LOWER(COALESCE(dms_documents.document_type, '')) LIKE ? ESCAPE '!'", [$needle])
                ->orWhereRaw("LOWER(COALESCE(dms_documents.search_text, '')) LIKE ? ESCAPE '!'", [$needle])
                ->orWhereRaw("LOWER(COALESCE(dms_documents.ocr_text, '')) LIKE ? ESCAPE '!'", [$needle]));
        }

        return $query;
    }

    /**
     * @param  Builder<DmsDocument>  $query
     */
    private function filterBySignature(Builder $query, ?string $state): void
    {
        if ($state === null || $state === '') {
            return;
        }

        if ($state === DocumentSignatureStatus::None) {
            $query->whereNotIn('dms_documents.id', array_merge(
                $this->signatures->documentIdsWithEnvelopeStatus('signed'),
                $this->signatures->documentIdsWithEnvelopeStatus('pending')
            ));

            return;
        }

        $query->whereIn('dms_documents.id', $this->signatures->documentIdsWithEnvelopeStatus($state));
    }
}
