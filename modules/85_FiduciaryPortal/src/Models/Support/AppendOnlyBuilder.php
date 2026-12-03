<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Models\Support;

use App\Support\Database\Immutability;
use Illuminate\Database\Eloquent\Builder;
use LogicException;

/**
 * Query builder of an append-only table. The model guard only runs on model events, so a mass `update()` or `delete()`
 * would bypass it; this builder refuses both (inserts are the only write).
 *
 * @template TModel of \Illuminate\Database\Eloquent\Model
 *
 * @extends Builder<TModel>
 */
class AppendOnlyBuilder extends Builder
{
    public function update(array $values)
    {
        $this->refuse('update');

        return parent::update($values);
    }

    public function delete()
    {
        $this->refuse('delete');

        return parent::delete();
    }

    public function forceDelete()
    {
        $this->refuse('delete');

        return parent::forceDelete();
    }

    private function refuse(string $operation): void
    {
        if (Immutability::isLifted()) {
            return;
        }

        throw new LogicException("This table is append-only: a {$operation} is refused.");
    }
}
