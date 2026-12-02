<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Modules\SoftwareMspOperations\Domain\Enums\ReleaseNoteStatus;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Models\MspReleaseNote;

/**
 * Release notes the software house / MSP publishes to its customers: drafts for the staff, published notes for the portal (all customers or a chosen few),
 * downloadable as a markdown document.
 */
final class ReleaseNoteService
{
    private const array FIELDS = ['product_name', 'version', 'title', 'summary', 'body', 'customer_ids'];

    /**
     * @return Collection<int, MspReleaseNote>
     */
    public function list(?string $status): Collection
    {
        return MspReleaseNote::query()
            ->when($status !== null && $status !== '', static fn (Builder $query) => $query->where('status', $status))
            ->orderByDesc('published_at')
            ->orderByDesc('created_at')
            ->get();
    }

    /**
     * @throws MspException release_note_not_found
     */
    public function find(string $id): MspReleaseNote
    {
        return MspReleaseNote::query()->find($id) ?? throw MspException::because('release_note_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): MspReleaseNote
    {
        return MspReleaseNote::query()->create(Arr::only($data, self::FIELDS) + ['status' => ReleaseNoteStatus::DRAFT, 'created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): MspReleaseNote
    {
        $note = $this->find($id);
        $note->fill(Arr::only($data, self::FIELDS) + ['updated_by' => $userId])->save();

        return $note->refresh();
    }

    public function publish(string $id, ?string $userId): MspReleaseNote
    {
        $note = $this->find($id);

        if ($note->status !== ReleaseNoteStatus::DRAFT) {
            throw MspException::because('release_note_not_draft');
        }

        $note->forceFill(['status' => ReleaseNoteStatus::PUBLISHED, 'published_at' => now(), 'updated_by' => $userId])->save();

        return $note->refresh();
    }

    public function delete(string $id, ?string $userId): void
    {
        $note = $this->find($id);
        $note->forceFill(['deleted_by' => $userId])->save();
        $note->delete();
    }

    /**
     * Published notes a customer may see.
     *
     * @return Collection<int, MspReleaseNote>
     */
    public function publishedFor(string $customerId): Collection
    {
        return MspReleaseNote::query()
            ->where('status', ReleaseNoteStatus::PUBLISHED->value)
            ->orderByDesc('published_at')
            ->get()
            ->filter(static fn (MspReleaseNote $note): bool => empty($note->customer_ids) || in_array($customerId, array_map('strval', (array) $note->customer_ids), true))
            ->values();
    }

    /**
     * The note as a markdown document for download.
     */
    public function markdown(MspReleaseNote $note): string
    {
        return '# '.$note->title."\n\n"
            .'**'.$note->product_name.'** — '.$note->version.($note->published_at !== null ? ' ('.$note->published_at->toDateString().')' : '')."\n\n"
            .($note->summary !== null && $note->summary !== '' ? '> '.$note->summary."\n\n" : '')
            .$note->body."\n";
    }
}
