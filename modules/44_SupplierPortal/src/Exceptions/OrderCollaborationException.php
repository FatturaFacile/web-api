<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Exceptions;

use App\Exceptions\BusinessRuleException;
use Illuminate\Http\JsonResponse;
use Symfony\Component\HttpFoundation\Response;

/**
 * A rule of the order collaboration (change proposals, shipping notices, shared files) refused the operation. The message
 * is translated from `lang/<locale>/supplier_orders.php` (errors.<code>) in the language of the request; the response
 * carries the stable `code` and the `params` so a client can also translate it by its own key (SUPPLIER_ORDERS.ERROR.<CODE>).
 */
final class OrderCollaborationException extends BusinessRuleException
{
    /**
     * @param  array<string, scalar|null>  $params
     */
    public function __construct(public readonly string $errorCode, public readonly array $params = [], public readonly int $status = Response::HTTP_UNPROCESSABLE_ENTITY)
    {
        parent::__construct((string) __('supplier_orders.errors.'.$errorCode, array_map(static fn (mixed $value): string => (string) $value, $params)));
    }

    /**
     * @param  array<string, scalar|null>  $params
     */
    public static function because(string $errorCode, array $params = [], int $status = Response::HTTP_UNPROCESSABLE_ENTITY): self
    {
        return new self($errorCode, $params, $status);
    }

    public function render(): JsonResponse
    {
        $response = $this->problemDetailsResponse('Business Rule Violation', $this->getMessage(), $this->status);
        $body = (array) $response->getData(true);
        $body['code'] = strtoupper($this->errorCode);
        $body['params'] = (object) $this->params;
        $response->setData($body);

        return $response;
    }
}
