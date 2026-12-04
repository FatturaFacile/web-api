<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Domain\Enums\SdsStatus;
use Modules\DangerousGoods\Jobs\RedispatchSdsRevisionJob;
use Modules\DangerousGoods\Models\SdsDocumentRevision;

/**
 * Revisions of the safety data sheet of a product: the PDF upload with its SHA-256 fingerprint, the publication that supersedes the active revision of the
 * same language and starts the dispatch to the customers of the last twelve months.
 */
final class SdsRevisionService
{
    public function __construct(private readonly TenantContext $tenantContext, private readonly ReachOpchimSdsDispatchService $dispatcher) {}

    /**
     * @return Collection<int, SdsDocumentRevision>
     */
    public function forProduct(string $productId, ?string $language = null): Collection
    {
        $this->product($productId);

        return SdsDocumentRevision::query()->where('product_id', $productId)
            ->when($language !== null, static fn ($query) => $query->where('language', $language))
            ->orderByDesc('revision_date')->orderByDesc('created_at')->get();
    }

    public function find(string $id): SdsDocumentRevision
    {
        return SdsDocumentRevision::query()->find($id) ?? throw DangerousGoodsException::because('SDS_REVISION_NOT_FOUND', [], 404);
    }

    /**
     * Stores the PDF and opens the revision as a draft.
     *
     * @param  array<string, mixed>  $data  language, version_number, revision_date, effective_date, reach_compliant, opchim_compliant, is_extended_sds, change_summary
     */
    public function create(string $productId, UploadedFile $file, array $data, ?string $userId): SdsDocumentRevision
    {
        $this->product($productId);
        $language = (string) $data['language'];
        $version = isset($data['version_number']) && $data['version_number'] !== '' ? (string) $data['version_number'] : $this->nextVersion($productId, $language);

        if (SdsDocumentRevision::query()->where('product_id', $productId)->where('language', $language)->where('version_number', $version)->exists()) {
            throw DangerousGoodsException::because('SDS_VERSION_EXISTS', ['version' => $version, 'language' => $language]);
        }

        $disk = (string) (config('dangerous_goods.sds.disk') ?: config('filesystems.private_disk', config('filesystems.default', 'local')));
        $hash = (string) hash_file('sha256', (string) $file->getRealPath());
        $path = $file->storeAs('dangerous-goods/sds/'.$this->tenantContext->getTenantId().'/'.$productId.'/'.$language, $version.'-'.substr($hash, 0, 12).'.pdf', $disk);

        return SdsDocumentRevision::query()->create([
            'product_id' => $productId,
            'version_number' => $version,
            'revision_date' => $data['revision_date'],
            'effective_date' => $data['effective_date'] ?? null,
            'language' => $language,
            'disk' => $disk,
            'file_path' => $path,
            'file_name' => $file->getClientOriginalName(),
            'file_hash_sha256' => $hash,
            'reach_compliant' => (bool) ($data['reach_compliant'] ?? true),
            'opchim_compliant' => (bool) ($data['opchim_compliant'] ?? false),
            'is_extended_sds' => (bool) ($data['is_extended_sds'] ?? false),
            'change_summary' => $data['change_summary'] ?? null,
            'status' => SdsStatus::Draft,
            'created_by' => $userId,
        ]);
    }

    /**
     * What publishing would do: the customers of the last twelve months that receive the revision.
     *
     * @return array{eligible_customers: int, will_receive: int, customer_ids: list<string>}
     */
    public function audience(string $revisionId): array
    {
        $revision = $this->find($revisionId);
        $eligible = app(SdsAudienceResolver::class)->customersWhoBought($revision->product_id);
        $reached = $this->dispatcher->audienceOf($revision);

        return ['eligible_customers' => count($eligible), 'will_receive' => count($reached), 'customer_ids' => $reached];
    }

    /**
     * Activates a draft: the active revision of the same product and language is superseded, then the dispatch to the customers is queued.
     */
    public function publish(string $revisionId, ?string $userId): SdsDocumentRevision
    {
        $published = DB::transaction(function () use ($revisionId, $userId): SdsDocumentRevision {
            $revision = SdsDocumentRevision::query()->whereKey($revisionId)->lockForUpdate()->first() ?? throw DangerousGoodsException::because('SDS_REVISION_NOT_FOUND', [], 404);

            if ($revision->status !== SdsStatus::Draft) {
                throw DangerousGoodsException::because('SDS_REVISION_NOT_DRAFT', ['version' => $revision->version_number]);
            }

            if (! Storage::disk($revision->disk)->exists($revision->file_path)) {
                throw DangerousGoodsException::because('SDS_FILE_MISSING');
            }

            SdsDocumentRevision::query()
                ->where('product_id', $revision->product_id)->where('language', $revision->language)->where('status', SdsStatus::Active->value)
                ->update(['status' => SdsStatus::Superseded->value]);

            $revision->update(['status' => SdsStatus::Active, 'published_by_user_id' => $userId, 'published_at' => now()]);

            return $revision;
        });

        RedispatchSdsRevisionJob::dispatch((string) $published->id, (string) $this->tenantContext->getTenantId())->onQueue(config('dangerous_goods.sds.queue'));

        return $published->refresh();
    }

    /** The next major version of the language: 1.0 for the first sheet, then 2.0, 3.0. */
    private function nextVersion(string $productId, string $language): string
    {
        $max = SdsDocumentRevision::query()->where('product_id', $productId)->where('language', $language)->pluck('version_number')
            ->map(static fn (mixed $version): int => (int) explode('.', (string) $version)[0])->max();

        return ((int) $max + 1).'.0';
    }

    private function product(string $productId): void
    {
        if (! Product::query()->whereKey($productId)->exists()) {
            throw DangerousGoodsException::because('PRODUCT_NOT_FOUND', [], 404);
        }
    }
}
