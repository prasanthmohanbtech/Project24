
using Project24.Product.Application.Common.Exceptions;

namespace Project24.Product.Application.Common.Validation;

public static class PaginationValidator
{
    public const int DefaultPageNumber = 1;

    public const int DefaultPageSize = 20;

    public const int MaxPageSize = 100;

    public static void Validate(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new RequestValidationException(
                "Page number must be greater than zero.");
        }

        if (pageSize < 1 || pageSize > MaxPageSize)
        {
            throw new RequestValidationException(
                $"Page size must be between 1 and {MaxPageSize}.");
        }

        long offset = ((long)pageNumber - 1) * pageSize;

        if (offset > int.MaxValue)
        {
            throw new RequestValidationException(
                "Pagination offset exceeds the supported limit.");
        }
    }
}
