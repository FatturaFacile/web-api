<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use App\Models\User;
use Illuminate\Contracts\Filesystem\Filesystem;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\SupplierCatalog\Models\SupplierOriginDocument;
use Modules\SupplierCatalog\Models\SupplierOriginDocumentItem;
use Modules\SupplierCatalog\Notifications\OriginDocumentExpiringNotification;

/**
 * Proofs of origin of the suppliers: the record with the articles it covers and its attachment, the list of the ones that
 * expire soon, and the alerts to the purchasing staff (at the configured days before the end of validity and once when overdue).
 */
final class OriginDocumentService
{
    /**
     * @param  array<string, mixed>  $data
     * @param  list<string>|null  $itemIds  articles covered; null leaves the links as they are, an empty list covers every article of the supplier
     */
    public function save(string $tenantId, ?SupplierOriginDocument $document, array $data, ?array $itemIds, ?UploadedFile $file): SupplierOriginDocument
    {
        $stored = null;

        try {
            return DB::transaction(function () use ($tenantId, $document, $data, $itemIds, $file, &$stored): SupplierOriginDocument {
                $previous = $document?->file_path;

                if ($document === null) {
                    $document = SupplierOriginDocument::create($data + ['tenant_id' => $tenantId, 'status' => SupplierOriginDocument::Active]);
                } else {
                    $document->update($data);
                }

                if ($itemIds !== null) {
                    SupplierOriginDocumentItem::query()->where('document_id', $document->id)->forceDelete();

                    foreach (array_values(array_unique($itemIds)) as $itemId) {
                        SupplierOriginDocumentItem::create(['tenant_id' => $tenantId, 'document_id' => $document->id, 'item_id' => $itemId]);
                    }
                }

                if ($file !== null) {
                    $stored = $this->disk()->putFileAs('supplier-origin-documents/'.$tenantId, $file, Str::uuid7().'.'.($file->getClientOriginalExtension() ?: 'bin'));
                    $document->forceFill(['file_path' => $stored, 'file_name' => mb_substr($file->getClientOriginalName(), 0, 255), 'file_mime' => $file->getClientMimeType()])->save();

                    if ($previous !== null) {
                        $this->disk()->delete($previous);
                    }
                }

                // A new date moves the alerts forward again.
                if (array_key_exists('valid_until', $data)) {
                    $document->forceFill(['last_alerted_at' => null, 'last_alert_days' => null])->save();
                }

                return $document->refresh();
            });
        } catch (\Throwable $exception) {
            if ($stored !== null) {
                $this->disk()->delete($stored);
            }

            throw $exception;
        }
    }

    public function delete(SupplierOriginDocument $document): void
    {
        $path = $document->file_path;

        DB::transaction(function () use ($document): void {
            SupplierOriginDocumentItem::query()->where('document_id', $document->id)->forceDelete();
            $document->delete();
        });

        if ($path !== null) {
            $this->disk()->delete($path);
        }
    }

    /**
     * @return list<string>
     */
    public function itemIds(SupplierOriginDocument $document): array
    {
        return SupplierOriginDocumentItem::query()->where('document_id', $document->id)->pluck('item_id')->map(static fn (mixed $id): string => (string) $id)->all();
    }

    /**
     * Active proofs that end within the given days (overdue ones included).
     *
     * @return Collection<int, SupplierOriginDocument>
     */
    public function expiring(int $days): Collection
    {
        return SupplierOriginDocument::query()
            ->where('status', SupplierOriginDocument::Active)
            ->whereNotNull('valid_until')
            ->whereDate('valid_until', '<=', now()->addDays($days)->toDateString())
            ->orderBy('valid_until')
            ->get();
    }

    /**
     * Sends the alerts that are due today for the active company.
     *
     * @return int the number of proofs alerted
     */
    public function alertDue(string $tenantId): int
    {
        $thresholds = collect((array) config('supplier_catalog.origin_alert_days', [30, 15, 7, 0]))->map(static fn (mixed $day): int => (int) $day)->sortDesc()->values();
        $recipients = $this->recipients($tenantId);
        $alerted = 0;

        foreach ($this->expiring((int) $thresholds->max()) as $document) {
            $daysLeft = (int) now()->startOfDay()->diffInDays($document->valid_until->copy()->startOfDay(), false);
            // The smallest threshold already reached; overdue proofs are alerted once under -1.
            $step = $daysLeft < 0 ? -1 : (int) $thresholds->filter(static fn (int $day): bool => $daysLeft <= $day)->min();

            if ($document->last_alert_days !== null && $document->last_alert_days <= $step) {
                continue;
            }

            foreach ($recipients as $user) {
                $user->notify((new OriginDocumentExpiringNotification(
                    (string) $document->id,
                    $document->document_type->value,
                    $document->number,
                    (string) $document->supplier_id,
                    $document->valid_until->toDateString(),
                    $daysLeft,
                ))->locale((string) ($user->locale ?: app()->getLocale())));
            }

            $document->forceFill(['last_alerted_at' => now(), 'last_alert_days' => $step])->save();
            $alerted++;
        }

        return $alerted;
    }

    public function disk(): Filesystem
    {
        return Storage::disk((string) config('supplier_catalog.disk'));
    }

    /**
     * @return Collection<int, User>
     */
    private function recipients(string $tenantId): Collection
    {
        $ids = DB::table('tenant_user')->where('tenant_id', $tenantId)->whereIn('role', (array) config('supplier_catalog.origin_alert_roles'))->pluck('user_id')->all();

        return User::query()->whereIn('id', $ids)->get();
    }
}
