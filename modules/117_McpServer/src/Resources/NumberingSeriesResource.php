<?php

declare(strict_types=1);

namespace Modules\McpServer\Resources;

use App\Models\DocumentSequence;
use Modules\McpServer\Contracts\McpResource;
use Modules\McpServer\Protocol\McpContext;

final class NumberingSeriesResource implements McpResource
{
    public function uri(): string
    {
        return 'fatturafacile://settings/numbering-series';
    }

    public function name(): string
    {
        return 'Numbering series';
    }

    public function description(): string
    {
        return 'Active document numbering series per document type and fiscal year: prefix, last number used and zero padding.';
    }

    public function read(McpContext $context): array
    {
        $series = DocumentSequence::query()->orderByDesc('fiscal_year')->orderBy('document_type')->limit(200)->get();

        return [
            'series' => $series->map(fn (DocumentSequence $row): array => [
                'document_type' => $row->document_type,
                'fiscal_year' => $row->fiscal_year,
                'prefix' => $row->prefix,
                'last_number' => $row->last_number,
                'padding' => $row->padding,
            ])->all(),
        ];
    }
}
