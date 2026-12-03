<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

/**
 * Paginated list of the print templates visible to the tenant (its own and the system templates), filterable by document type, sheet and name.
 */
final readonly class GetPrintTemplatesQuery
{
    public function __construct(
        public ?DocumentType $documentType = null,
        public ?PageSize $pageSize = null,
        public ?string $search = null,
        public int $page = 1,
        public int $perPage = 25,
    ) {}

    /**
     * @return LengthAwarePaginator<int, PrintDocumentTemplate>
     */
    public function handle(): LengthAwarePaginator
    {
        $query = PrintDocumentTemplate::query()->orderByDesc('is_default_for_tenant')->orderBy('name');

        if ($this->documentType !== null) {
            $query->where('document_type', $this->documentType->value);
        }

        if ($this->pageSize !== null) {
            $query->where('page_size', $this->pageSize->value);
        }

        if ($this->search !== null && trim($this->search) !== '') {
            $needle = '%'.str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], mb_strtolower(trim($this->search))).'%';
            $query->where(static function ($inner) use ($needle): void {
                $inner->whereRaw('LOWER(name) LIKE ?', [$needle])->orWhereRaw('LOWER(COALESCE(description, \'\')) LIKE ?', [$needle]);
            });
        }

        return $query->paginate(perPage: max(1, min(100, $this->perPage)), page: max(1, $this->page));
    }
}
