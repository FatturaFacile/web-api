<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Symfony\Component\HttpFoundation\Response;

/**
 * Reads the active branch of the request (`X-Active-Branch-Id`). A header that names a branch is validated at once, so a branch the user may not see is
 * refused before any data is read; without the header the lookups stay lazy and cost nothing.
 */
final class ResolveActiveBranch
{
    public function __construct(private readonly ActiveBranchContext $context) {}

    public function handle(Request $request, Closure $next): Response
    {
        $header = $request->headers->get(ActiveBranchContext::HEADER);
        $this->context->request($header === null ? null : (string) $header);

        if ($this->context->requested() !== null) {
            $this->context->branchIds();
        }

        return $next($request);
    }
}
